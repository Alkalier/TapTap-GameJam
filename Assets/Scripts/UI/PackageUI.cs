using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageUI : MonoBehaviour
{
    public static PackageUI Instance;
    public List<Transform> iconPostionList = new List<Transform>();
    private List<GameObject> packageIconList = new List<GameObject>();
    private PackageService packageService;

    void Awake()
    {
        if (Instance)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        packageService = GameContext.Instance.PackageService;
    }

    //刷新背包UI内容
    public void UpdateUI()
    {
        for (int i = 0; i < packageIconList.Count; i++)
        {
            Destroy(packageIconList[i].gameObject);
        }
        int ItemNum = packageService.GetPackageItemCount();
        List<PackageItemData> items = packageService.GetItemList();
        int itemPositionIndex = 0;
        for (int i = 0; i < ItemNum; ++i)
        {
            Item item = GameContext.Instance.ItemService.GetPackageItem(items[i].id);
            if (item == null) continue;
            else
            {
                GameObject go = Instantiate(item.gameObject, iconPostionList[itemPositionIndex]);
                packageIconList.Add(go);
                itemPositionIndex++;
            }
        }
    }

    // 清空背包内容
    public void ClearPackage()
    {
        GameContext.Instance.PackageService.ClearPackage();
        UpdateUI();
    }

    public void ClosePackageUI()
    {
        gameObject.SetActive(false);
        WwiseManager.Play(WwiseEvents.ButtonClick);
    }

    public void ShowPackageUI()
    {
        gameObject.SetActive(true);
        WwiseManager.Play(WwiseEvents.ButtonClick);
        UpdateUI();
    }
}
