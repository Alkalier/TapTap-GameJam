using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestaurantRadio : HotspotSceneItem
{
    [SerializeField] private RadioUI radioUI;
    [SerializeField] private RectTransform startPosC;
    [SerializeField] private RectTransform endPosC;
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
    }
    protected override void InitializeState()
    {
        base.InitializeState();        
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "SpecialSceneGroup") Hide();
        }
        else
        {
            if(SceneManager.GetActiveScene().name != "Moao's Room") Hide();
        }
    }
    private void FirstStage()
    {
        //TODO:显示特写物品
        DOTweenUIUtility.UI_MoveAndFadeIn(radioUI.gameObject, startPosC, endPosC);
    }
    private void SecondStage()
    {
        //TODO:显示特写物品
    }
}
