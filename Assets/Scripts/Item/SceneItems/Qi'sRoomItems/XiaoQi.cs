using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XiaoQi : NormalSceneItem
{
    void Awake()
    {
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR"))
            Hide();
    }

    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() => { GameContext.Instance.DiaLogManager.StartDialog(156, null, false); });
    }
}
