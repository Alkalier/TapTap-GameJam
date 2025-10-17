using System.Collections.Generic;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class PackageData
{
    public static PackageData _instance;
    public static PackageData Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new PackageData();
            }
            return _instance;
        }
    }

    public List<PackageItem> items = new List<PackageItem>();

    public bool AddItem(int _id)
    {
        foreach (var item in items)
        {
            if (item.id == _id)
            {
                item.num++;
                return true;
            }
        }
        PackageItem newitem = new PackageItem();
        newitem.id = _id;
        newitem.num = 1;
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

    public bool ReduceItem(PackageItem _item, int _num)
    {
        foreach (var item in items)
        {
            if (item.id == _item.id)
            {
                if (item.num >= _num)
                {
                    item.num -= _num;
                    if (item.num == 0) DeleteItem(_item);
                    return true;
                }
                else return false;
            }
        }
        Debug.LogError("物品不存在");
        return false;
    }

    public void SavePackage()
    {
        string inventoryJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("PackageLocalDate", inventoryJson);
        PlayerPrefs.Save();
    }

    public List<PackageItem> LoadPackage()
    {
        if (items != null)
        {
            return items;
        }
        if (PlayerPrefs.HasKey("PackageLocalDate"))
        {
            string inventoryJson = PlayerPrefs.GetString("PackageLocalDate");
            PackageData packageLocalData = JsonUtility.FromJson<PackageData>(inventoryJson);
            items = packageLocalData.items;
            return items;
        }
        else
        {
            items = new List<PackageItem>();
            return items;
        }
    }
}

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