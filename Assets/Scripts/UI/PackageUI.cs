using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageUI : MonoBehaviour
{
    public static PackageUI Instance;
    [SerializeField] public TextMeshProUGUI packageItemText;
    [SerializeField] public Button itemUseButton;
    [SerializeField] public Image backgroundImage;
    public Transform packageItemGroup;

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
    }

    //刷新背包UI内容
    public void UpdateUI()
    {
        for (int i = 0; i < packageItemGroup.childCount; i++)
        {
            Destroy(packageItemGroup.GetChild(i).gameObject);
        }
        int ItemNum = GameContext.Instance.PackageService.GetPackageItemCount();
        List<PackageItemData> items = GameContext.Instance.PackageService.GetItemList();
        for (int i = 0; i < ItemNum; ++i)
        {
            Item item = GameContext.Instance.ItemService.GetPackageItem(items[i].id);
            if (item == null) continue;
            else Instantiate(item.gameObject, packageItemGroup);
        }
    }

    public void OnBackgroundClick()
    {
        if (itemUseButton.gameObject.activeInHierarchy)
            itemUseButton.gameObject.SetActive(false);
        else
            gameObject.SetActive(false);
    }
}
