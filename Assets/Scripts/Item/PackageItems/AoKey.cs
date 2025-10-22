using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOkey : HotspotPackageItem
{
    public int targetDownAP = 5;
    private int lastAP;
    private int sumDownAP = 0;
    void Awake()
    {
        lastAP = GameDataManager.GetCurrentAp();
    }
    protected override void InitializeUses()
    {
        EventCenter.AddListener(GameEvents.OnActionPointChanged, Forgive);
    }

    private void Forgive()
    {
        if (lastAP - GameDataManager.GetCurrentAp() < 0)
        {
            lastAP = GameDataManager.GetCurrentAp();
            return;
        }
        else
        {
            sumDownAP += lastAP - GameDataManager.GetCurrentAp();
            lastAP = GameDataManager.GetCurrentAp();
        }

        if (sumDownAP >= targetDownAP)
        {
            EventCenter.RemoveListener(GameEvents.OnActionPointChanged, Forgive);
            //TODO 丢失物品，场景中重现，提示
        }
    }
}