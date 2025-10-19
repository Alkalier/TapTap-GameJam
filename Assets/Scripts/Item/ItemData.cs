using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Item/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemId;               //物品ID
    public string itemName;             //物品名称
    public bool isHotspot;              //是否为热点物品
    
}