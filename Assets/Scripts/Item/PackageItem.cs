using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
public abstract class PackageItem : Item
{
    [Header("基础设置")]
    public ItemData itemData;
    public int stackSize = 1;
    public bool canUse = true;
    public bool consumeOnUse;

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
    protected virtual void OnMouseEnter()
    {
        isHovering = true;
        lastCursorType = cursorService.GetCursorType();
        cursorService.SetCursor(cursorType);
    }
    protected virtual void OnMouseExit()
    {
        isHovering = false;
        hoverTime = 0;
        isExaming = false;
        cursorService.SetCursor(lastCursorType);
        //TODO:调用UI接口，关闭物品介绍


    }
    protected virtual void OnMouseDown()
    {
        if (canUse)
        {
            //TODO:显示使用UI
            GameDataManager.SetCurrentItemID(itemId);


            //测试用 后期删掉
            Use();
        }
    }
    public abstract void Examine();
    public abstract bool Use();
    public abstract void UpdateUseState();
    public abstract void UpdateState();
    protected abstract void Init();
    
    
}