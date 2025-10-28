using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MoaosDoll : NormalSceneItem
{
    protected override void InitState()
    {
        base.InitState();
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "Moao's Room") Hide();
        }
        else
        {
            if (SceneManager.GetActiveScene().name != "Li's Room") Hide();
        }
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Doll);
    }
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(() => { });
    }
}
