using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TestHotspotSceneItem : HotspotSceneItem
{
    UnityEvent OnFirstState = new UnityEvent();
    UnityEvent OnSecondState = new UnityEvent();
    UnityEvent OnThirdState = new UnityEvent();
    protected override void InitializeInteracts()
    {
        OnFirstState.AddListener(TestInteract_1);
        OnSecondState.AddListener(TestInteract_2);
        OnThirdState.AddListener(TestInteract_3);
        OnInteracts.Add(OnFirstState);
        OnInteracts.Add(OnSecondState);
        OnInteracts.Add(OnThirdState);

    }
    private void TestInteract_1()
    {
        int ap = GameDataManager.GetCurrentAp();
        Debug.Log($"行动成功！当前为一阶段，当前AP点数：{ap}");
        foreach (var flag in flagConditions[currentState].flags)
        {
            flagService.Reach(flag);
        }
    }
    private void TestInteract_2()
    {
        int ap = GameDataManager.GetCurrentAp();
        Debug.Log($"行动成功！当前为二阶段，当前AP点数：{ap}");
        foreach (var flag in flagConditions[currentState].flags)
        {
            flagService.Reach(flag);
        }
    }
    private void TestInteract_3()
    {
        int ap = GameDataManager.GetCurrentAp();
        Debug.Log($"行动成功！当前为三阶段，当前AP点数：{ap}");
    }
}