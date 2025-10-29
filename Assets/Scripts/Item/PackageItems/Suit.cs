using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Suit : NormalPackageItem
{
    public int targetDownAP = 5;
    private int lastAP;
    private int sumDownAP = 0;
    void Awake()
    {
        lastAP = GameDataManager.GetCurrentAp();
    }
    protected override void InitializeUse()
    {
        OnUse.AddListener(() => { });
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
            GameContext.Instance.DiaLogManager.DisplayText("我", "好像有什么东西消失了...",MoveOut);
        }
    }
    private void MoveOut()
    {
        packageService.DeleteItem(itemId);
        EventCenter.RemoveListener(GameEvents.OnActionPointChanged, Forgive);
        Destroy(gameObject);
    }
}