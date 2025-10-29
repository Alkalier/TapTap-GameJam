using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class SceneItem : Item
{
    [Header("基础设置")]
    public bool isInteractable = true;
    public bool isPickable = true;
    public bool destoryOnPickup = true;
    public bool outLineOnHover = true;
    public bool isDisplayText = true;
    private Material standardMaterial;

    [Header("缩放设置")]
    public float scaleMultiplier = 1.05f;
    public float scaleSpeed = 10f;
    public bool scaleOnHover = true;

    [Header("光标设置")]
    public CursorType cursorType = CursorType.Default;
    public bool cursorOnHover = true;
    protected CursorType lastCursorType = CursorType.Default;

    protected FlagService flagService;
    protected CursorService cursorService;
    protected PackageService packageService;
    private Vector3 originalScale; // 初始缩放（保存物体原始大小）
    private bool isHovering = false; // 当前是否正在悬停
    public GameObject obj;
    public RectTransform startPos;
    public RectTransform endPos;
    Vector3 targetScale;

    protected virtual void OutLine()
    {
        standardMaterial = GetComponent<Image>().material;
        GetComponent<Image>().material = GameContext.Instance.outlineMaterial;
    }

    protected virtual void RecoverMaterial()
    {
        GetComponent<Image>().material = standardMaterial;
    }

    protected virtual void OnHover()
    {
        if (scaleOnHover)
        {
            targetScale = originalScale * scaleMultiplier;
            isHovering = true;
        }
        if (cursorOnHover)
        {
            lastCursorType = cursorService.GetCursorType();
            cursorService.SetCursor(cursorType);
        }
        if (outLineOnHover)
        {
            OutLine();
        }
        WwiseManager.Play(WwiseEvents.ButtonOn);
    }
    protected virtual void OnExit()
    {
        if (scaleOnHover)
        {
            targetScale = originalScale;
            isHovering = false;
        }
        if (cursorOnHover)
        {
            cursorService.SetCursor(lastCursorType);
        }
        if (outLineOnHover)
        {
            RecoverMaterial();
        }
    }

    protected virtual void Start()
    {
        flagService = GameContext.Instance.FlagService;
        cursorService = GameContext.Instance.CursorService;
        packageService = GameContext.Instance.PackageService;
        itemId = itemData.itemId;
        Init();
        originalScale = transform.localScale;
        targetScale = transform.localScale;
    }

    protected virtual void Update()
    {
        UpdateScale();
    }
    protected virtual void UpdateScale()
    {
        if (!scaleOnHover || !isInteractable) return;

        if (Vector3.Distance(transform.localScale, targetScale) > 0.001f)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                targetScale,
                Time.deltaTime * scaleSpeed
            );
        }
        else
        {
            transform.localScale = targetScale;
        }
    }
    // 鼠标进入物体时
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (!isInteractable) return;
        OnHover();
    }

    // 鼠标离开物体时
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (!isInteractable) return;
        OnExit();
    }

    // 鼠标点击时触发交互
    public override void OnPointerDown(PointerEventData eventData)
    {

        if (!isInteractable) return;
        Interact();

        if (!isDisplayText) return;
        DisplayText();
        ShowObj();
    }

    public virtual void PickUp()
    {
        if (!isPickable) return;
        Debug.Log($"PickUp物体{itemId}");
        OnPickup?.Invoke();
        packageService.AddItem(itemId);
        if (destoryOnPickup) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
    public virtual void Hide()
    {
        CanvasGroup canvasGroup;
        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        isInteractable = false;
        canvasGroup.blocksRaycasts = false;
    }
    public UnityEvent OnPickup;
    public override void ResetItem()
    {

    }
    protected virtual void ShowObj()
    {
        if (obj == null) return;

        DOTweenUIUtility.UI_MoveAndFadeIn(obj, startPos, endPos);

    }
    protected abstract void UpdateState();
    public abstract void Interact();
    protected abstract void Init();
    protected abstract bool IsFlagReached();
    public override bool Use()
    {
        return false;
    }
    protected abstract void DisplayText();
}