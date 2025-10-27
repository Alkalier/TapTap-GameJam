using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
[Serializable]
public abstract class Item : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler
{
    [NonSerialized]public string itemId;
    public ItemData itemData;

    public abstract void OnPointerDown(PointerEventData eventData);
    public abstract void OnPointerEnter(PointerEventData eventData);
    public abstract void OnPointerExit(PointerEventData eventData);

    /// <summary>
    /// 背包物品用接口：使用背包物品
    /// </summary>
    /// <returns></returns>
    public abstract bool Use();
    public abstract void ResetItem();

}