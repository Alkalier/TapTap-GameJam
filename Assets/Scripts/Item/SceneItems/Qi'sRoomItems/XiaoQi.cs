using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class XiaoQi : NormalSceneItem
{
    void Awake()
    {
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")
            && SceneManager.GetActiveScene().name != "Study")
        {
            Hide();
        }
        if (GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")
            && SceneManager.GetActiveScene().name != "Qi's Room")
        {
            Hide();
        }
            
    }

    protected override void InitializeInteract()
    {
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")) return;
        OnInteract.AddListener(() => { GameContext.Instance.DiaLogManager.StartDialog(156, null, false); });
    }
}
