using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class TestNormalSceneItem : NormalSceneItem
{
    float times = 0;

    /// <summary>
    /// 初始化OnInteract事件
    /// </summary>
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(TestInteract);
        
    }

    private void TestInteract()
    {
        int ap = GameDataManager.GetCurrentAp();
        GameContext.Instance.SaveLoadService.LoadAutoSave(1);
        
        Debug.Log($"{GameContext.Instance.PackageService.GetPackageItemCount()}, {GameDataManager.GetCurrentAp()}");
        // Debug.Log($"行动成功！当前AP点数：{ap}");
    }
    protected override void Update()
    {
        base.Update();
        times += Time.deltaTime;
        if (times >= 10)
        {
            flagService.Reach("Test");
        }
        // Debug.Log(flagService.IsReached("Test"));
    }
}