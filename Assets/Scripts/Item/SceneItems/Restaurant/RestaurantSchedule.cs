using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestaurantSchedule : HotspotSceneItem
{
    public void Awake()
    {
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "SpecialSceneGroup") gameObject.SetActive(false);
        }
        else
        {
            if(SceneManager.GetActiveScene().name != "Qi's Room") gameObject.SetActive(false);
        }
    }
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
    }
    private void FirstStage()
    {
        
    }
}
