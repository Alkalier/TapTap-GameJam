using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public abstract class Item : MonoBehaviour
{
    [NonSerialized]public string itemId;
    public ItemData itemData;
    /// <summary>
    /// 背包物品用接口：使用背包物品
    /// </summary>
    /// <returns></returns>
    public abstract bool Use();
}