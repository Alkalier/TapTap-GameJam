using System;
using System.Collections.Generic;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class PackageService
{
    public List<PackageItem> items = new List<PackageItem>();

    public bool AddItem(int _id, int _num = 1)
    {
        foreach (var item in items)
        {
            if (item.id == _id)
            {
                item.num += _num;
                return true;
            }
        }
        PackageItem newitem = new PackageItem();
        newitem.id = _id;
        newitem.num = _num;
        newitem.isNew = true;
        items.Add(newitem);
        return true;
    }

    public PackageItem GetItem(int _id)
    {
        foreach (var item in items)
        {
            if (item.id == _id)
            {
                item.num++;
                return item;
            }
        }
        Debug.Log("物品不存在");
        return null;
    }

    public bool DeleteItem(PackageItem _item)
    {
        return items.Remove(_item);
    }

    public bool ReduceItem(int _id, int _num)
    {
        foreach (var item in items)
        {
            if (item.id == _id)
            {
                if (item.num >= _num)
                {
                    item.num -= _num;
                    if (item.num == 0) DeleteItem(item);
                    return true;
                }
                else return false;
            }
        }
        Debug.LogError("物品不存在");
        return false;
    }

    public List<PackageItem> SavePackage()
    {
        return items;
    }

    public void LoadPackage(List<PackageItem> _items)
    {
        items.Clear();
        foreach (var item in _items)
        {
            items.Add(item);
        }
    }
}

[Serializable]
public class PackageItem
{
    public int id;
    public int num;
    public bool isNew;

    public override string ToString()
    {
        return string.Format("[id]:{0} [num]:{1}", id, num);
    }
}