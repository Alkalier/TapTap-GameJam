using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemService
{
    private Dictionary<string, Item> _sceneItemMap = new Dictionary<string, Item>();
    private Dictionary<string, Item> _packageItemMap = new Dictionary<string, Item>();
    public void Initialize(List<GameObject> sceneItems, List<GameObject> packageItems)
    {
        foreach (var itemO in sceneItems)
        {
            Item item = itemO.GetComponent<Item>();
            if (item.itemData == null)
            {
                Debug.LogWarning($"场景物品{item}Data未配置！");
                continue;
            }
            if (item.itemData.itemId == null)
            {
                Debug.LogWarning($"场景物品{item}ID为空！");
                continue;
            }
            if (_sceneItemMap.ContainsKey(item.itemData.itemId))
            {
                Debug.LogWarning($"场景物品{item}的ID：{item.itemData.itemId}重复出现！");
                continue;
            }
            Debug.Log($"场景物品ID：{item.itemData.itemId}加入成功");
            _sceneItemMap.Add(item.itemData.itemId, item);
        }

        foreach(var itemO in packageItems)
        {
            Item item = itemO.GetComponent<Item>();
            if (item.itemData.itemId == null)
            {
                Debug.LogWarning($"背包物品{item}ID为空！");
                continue;
            }
            if (_packageItemMap.ContainsKey(item.itemData.itemId))
            {
                Debug.LogWarning($"背包物品{item}的ID：{item.itemData.itemId}重复出现！");
                continue;
            }
            Debug.Log($"背包物品ID：{item.itemData.itemId}加入成功");
            _packageItemMap.Add(item.itemData.itemId, item);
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

    public Item GetPackageItem(string itemId)
    {
        if (!_packageItemMap.ContainsKey(itemId))
        {
            Debug.LogError($"ID:{itemId}不存在！");
            return null;
        }
        return _packageItemMap[itemId];
    }

    public Item GetPackageItem(Item item)
    {
        if (_packageItemMap.ContainsKey(item.itemId))
        {
            Debug.LogError($"物品ID:{item.itemId}不存在！");
            return null;
        }
        return _packageItemMap[item.itemId];
    }
    public void ReloadItems()
    {
        foreach (var item in _packageItemMap)
        {
            item.Value.ResetItem();
        }
        foreach(var item in _sceneItemMap)
        {
            item.Value.ResetItem();
        }
    }
}