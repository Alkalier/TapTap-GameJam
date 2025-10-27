using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public abstract class PackageItem : Item
{
    private int stackSize = 1;
    [Header("基础设置")]
    public bool canUse = true;

    [Header("信息设置")]
    public float examineTime = 1.5f;
    [Header("光标设置")]
    public CursorType cursorType = CursorType.Default;
    private CursorType lastCursorType;
    protected CursorService cursorService;
    protected bool isHovering;
    protected FlagService flagService;
    public float hoverTime;
    private bool isExaming = false;
    protected virtual void Start()
    {
        flagService = GameContext.Instance.FlagService;
        cursorService = GameContext.Instance.CursorService;
        itemId = itemData.itemId;
        Init();
    }
    protected virtual void Update()
    {
        if (!isHovering || isExaming) return;
        if (isHovering) hoverTime += Time.deltaTime;
        if(hoverTime > examineTime)
        {
            Examine();
            isExaming = true;
        }
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        lastCursorType = cursorService.GetCursorType();
        cursorService.SetCursor(cursorType);
        DisplayItemText();
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        hoverTime = 0;
        isExaming = false;
        GameDataManager.SetCurrentItemID("");
        cursorService.SetCursor(lastCursorType);
        //TODO:调用UI接口，关闭物品介绍
        PackageUI.Instance.packageItemText.gameObject.SetActive(false);

    }    
    public override void ResetItem()
    {
        
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (canUse)
        {
            GameDataManager.SetCurrentItemID(itemId);
            //TODO:显示使用UI
            Button button = PackageUI.Instance.itemUseButton;
            button.transform.position = transform.position + new Vector3(100, 0, 0);
            //绑定按钮事件
            button.onClick.AddListener(delegate
            {
                GameContext.Instance.ItemService.GetPackageItem(GameDataManager.GetCurrentItemID()).Use();
            }
            );
            button.gameObject.SetActive(true);


            // TODO:测试用 后期删掉
            // Use();
        }
    }
    protected abstract void Examine();
    protected abstract void UpdateUseState();
    protected abstract void UpdateState();
    protected abstract void Init();
    protected abstract void DisplayItemText();
}