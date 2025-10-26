using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XiaoLi : NormalSceneItem
{
    void Awake()
    {
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR"))
            Hide();
    }

    protected override void InitializeInteract()
    {
        // TODO: dialog
        OnInteract.AddListener(() => { });
    }
}
