using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class TestNormalSceneItem : NormalSceneItem
{
    float times = 0;
    protected override void Init()
    {
        InitializeInteract();
    }

    protected override void InitializeInteract()
    {
        OnInteract.AddListener(TestInteract);
        
    }

    private void TestInteract()
    {
        int ap = GameDataManager.GetCurrentAp();
        // GameContext.Instance.PackageService.AddItem(1, 2);
        // GameContext.Instance.FlagService.Reach("Test");
        // GameContext.Instance.DiaLogManager.StartDialog(GameContext.Instance.DiaLogManager.dialogDataFile, 0);
        GameContext.Instance.SaveLoadService.LoadAutoSave(2);
        
        Debug.Log($"行动成功！当前AP点数：{ap}");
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