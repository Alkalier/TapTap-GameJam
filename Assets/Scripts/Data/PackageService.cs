using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class PackageService
{
    private List<PackageItemDate> items = new List<PackageItemDate>();
    private int packageSize = 10;

    public void SetPackageSize(int _val) => packageSize = _val;

    public int GetPackageSize()
    {
        return packageSize;
    }

    public int GetPackageItemCount()
    {
        return items.Count;
    }

    public bool AddItem(string _id, int _num = 1)
    {
        if (items.Count >= packageSize)
        {
            Debug.Log("背包已满");
            return false;
        }
        foreach (var item in items)
        {
            if (item.id == _id)
            {
                item.num += _num;
                return true;
            }
        }
        PackageItemDate newitem = new PackageItemDate();
        newitem.id = _id;
        newitem.num = _num;
        newitem.isNew = true;
        items.Add(newitem);
        return true;
    }

    public PackageItemDate GetItem(string _id)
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

    public bool DeleteItem(PackageItemDate _item)
    {
        return items.Remove(_item);
    }

    public bool DeleteItem(string _id)
    {
        PackageItemDate targetItem = GetItem(_id);
        if (targetItem == null) return false;
        else
        {
            items.Remove(targetItem);
            return true;
        }
    }

    public bool ReduceItem(string _id, int _num)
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

    public List<PackageItemDate> SavePackage()
    {
        return items;
    }

    public void LoadPackage(List<PackageItemDate> _items)
    {
        items.Clear();
        foreach (var item in _items)
        {
            items.Add(item);
        }
    }
}

[Serializable]
public class PackageItemDate
{
    public string id;
    public int num;
    public bool isNew;

    public override string ToString()
    {
        return string.Format("[id]:{0} [num]:{1}", id, num);
    }
}