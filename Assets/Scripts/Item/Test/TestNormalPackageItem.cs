using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class TestNormalPackageItem : NormalPackageItem
{
    protected override void InitializeUse()
    {
        OnUse.AddListener(TestUse);
    }
    private void TestUse()
    {
        int ap = GameDataManager.GetCurrentAp();
        
        Debug.Log($"使用成功！当前AP点数：{ap}");
    }
}