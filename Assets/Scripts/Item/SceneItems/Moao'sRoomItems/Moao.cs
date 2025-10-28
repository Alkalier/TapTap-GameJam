using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Moao : NormalSceneItem
{
    protected override void InitState()
    {
        base.InitState();
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")
            && SceneManager.GetActiveScene().name != "Study")
        {
            Hide();
        }
        if (GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")
            && SceneManager.GetActiveScene().name != "Moao's Room")
        {
            Hide();
        }
        if (GameStateManager.Instance.GetCurrentGameState() == 2) Hide();
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")) isInteractable = false;
    }
    protected override void UpdateState()
    {
        base.UpdateState();
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")
            && SceneManager.GetActiveScene().name != "Study")
        {
            Hide();
        }
        if (GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")
            && SceneManager.GetActiveScene().name != "Moao's Room")
        {
            Hide();
        }
        if (GameStateManager.Instance.GetCurrentGameState() == 2) Hide();
        if (!GameContext.Instance.FlagService.IsReached("FLG_STAGE01_AP_CLEAR")) isInteractable = false;
    }
    protected override void InitializeInteract()
    {
        
        OnInteract.AddListener(() => { GameContext.Instance.DiaLogManager.StartDialog(167, null, false); });
    }
}
