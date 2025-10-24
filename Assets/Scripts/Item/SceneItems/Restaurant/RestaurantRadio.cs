using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestaurantRadio : HotspotSceneItem
{
    [SerializeField] private RadioUI radioUI;
    public void Awake()
    {
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "SpecialSceneGroup") gameObject.SetActive(false);
        }
        else
        {
            if(SceneManager.GetActiveScene().name != "Moao's Room") gameObject.SetActive(false);
        }
    }
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
    }
    private void FirstStage()
    {
        //TODO:显示特写物品
        radioUI.gameObject.SetActive(true);
    }
    private void SecondStage()
    {
        //TODO:显示特写物品
    }
}
