using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public abstract class SceneItem : MonoBehaviour
{
    [Header("基础设置")]
    public ItemData itemData;
    public bool isInteractable = true;
    public bool isPickable = true;
    public bool showOutlineOnHover = true;
    public bool destoryOnPickup = true;
    public CursorType cursorType;
    protected FlagService flagService;
    public abstract bool UpdateState();
    public abstract void Interact();
    protected abstract void Init();
    protected virtual void Start()
    {
        flagService = GameContext.Instance.FlagService;
        Init();
    }
    public virtual void Highlight(bool isHighlighted)
    {

        //TODO:实现高亮逻辑（如轮廓发光）
        
    }
    public virtual void PickUp()
    {
        if (!isPickable) return;

        //TODO:场景物品加入背包操作(包括判断是否可以加入背包,生成背包物品)

        OnPickup?.Invoke();

        if (destoryOnPickup) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
    
    public UnityEvent OnPickup;
}