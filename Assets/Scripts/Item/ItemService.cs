using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemService
{
    private Dictionary<string, Item> _sceneItemMap = new Dictionary<string, Item>();
    private Dictionary<string, Item> _backpackItemMap = new Dictionary<string, Item>();
    public void Initialize(List<Item> sceneItems, List<Item> backpackItems)
    {
        foreach (var item in sceneItems)
        {
            if (item.itemId == null)
            {
                Debug.LogWarning($"场景物品{item}ID为空！");
                continue;
            }
            if (_sceneItemMap.ContainsKey(item.itemId))
            {
                Debug.LogWarning($"场景物品{item}的ID：{item.itemId}重复出现！");
                continue;
            }
            _sceneItemMap.Add(item.itemId, item);
        }

        foreach(var item in backpackItems)
        {
            if (item.itemId == null)
            {
                Debug.LogWarning($"背包物品{item}ID为空！");
                continue;
            }
            if (_sceneItemMap.ContainsKey(item.itemId))
            {
                Debug.LogWarning($"背包物品{item}的ID：{item.itemId}重复出现！");
                continue;
            }
            _backpackItemMap.Add(item.itemId, item);
        }
    }
    public Item GetSceneItem(string itemId)
    {
        if (_sceneItemMap.ContainsKey(itemId))
        {
            Debug.LogError($"ID:{itemId}不存在！");
            return null;
        }
        return _sceneItemMap[itemId];
    }
    public Item GetSceneItem(Item item)
    {
        if (_sceneItemMap.ContainsKey(item.itemId))
        {
            Debug.LogError($"物品ID:{item.itemId}不存在！");
            return null;
        }
        return _sceneItemMap[item.itemId];
    }

    public Item GetBackpackItem(string itemId)
    {
        if (_backpackItemMap.ContainsKey(itemId))
        {
            Debug.LogError($"ID:{itemId}不存在！");
            return null;
        }
        return _backpackItemMap[itemId];
    }

    public Item GetBackpackItem(Item item)
    {
        if (_backpackItemMap.ContainsKey(item.itemId))
        {
            Debug.LogError($"物品ID:{item.itemId}不存在！");
            return null;
        }
        return _backpackItemMap[item.itemId];
    }

}