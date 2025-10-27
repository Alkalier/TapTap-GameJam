using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moao : NormalSceneItem
{
    void Awake()
    {
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR"))
            Hide();
    }

    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() => { GameContext.Instance.DiaLogManager.StartDialog(167, null, false); });
    }
}
