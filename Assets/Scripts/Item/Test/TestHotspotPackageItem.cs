using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class TestHotspotPackageItem : HotspotPackageItem
{
    ItemService itemService;
    protected override void InitializeUses()
    {
        OnUses.Add(new UnityEvent());
        OnUses.Add(new UnityEvent());
        OnUses.Add(new UnityEvent());
        OnUses[0].AddListener(TestUse1);
        OnUses[1].AddListener(TestUse2);
        OnUses[2].AddListener(TestUse3);
    }
    private void TestUse1()
    {
        int ap = GameDataManager.GetCurrentAp();
        itemService = GameContext.Instance.ItemService;
        Debug.Log($"使用成功！当前AP点数：{ap}");
        foreach (var flag in flagConditions[currentState].flags)
        {
            flagService.Reach(flag);
        }
    }
    private void TestUse2()
    {
        int ap = GameDataManager.GetCurrentAp();

        Debug.Log($"使用成功！当前AP点数：{ap}");
        foreach (var flag in flagConditions[currentState].flags)
        {
            flagService.Reach(flag);
        }
    }
    private void TestUse3()
    {
        int ap = GameDataManager.GetCurrentAp();
        itemService.GetPackageItem(GameDataManager.GetCurrentItemID()).Use();
        Debug.Log($"使用成功！当前AP点数：{ap}");
    }
}