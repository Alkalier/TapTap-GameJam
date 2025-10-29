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
    protected PackageService packageService;
    protected virtual void Start()
    {
        flagService = GameContext.Instance.FlagService;
        cursorService = GameContext.Instance.CursorService;
        packageService = GameContext.Instance.PackageService;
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
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        hoverTime = 0;
        isExaming = false;
        GameDataManager.SetCurrentItemID("");
        cursorService.SetCursor(lastCursorType);

    }    
    public override void ResetItem()
    {
        
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (canUse)
        {
            GameDataManager.SetCurrentItemID(itemId);
            Use();
            DisplayItemText();
        }
    }
    protected abstract void Examine();
    protected abstract void UpdateUseState();
    protected abstract void UpdateState();
    protected abstract void Init();
    protected abstract void DisplayItemText();
}