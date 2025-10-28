using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdoptionRecord : HotspotSceneItem
{
    [SerializeField] private GameObject FirstObj;
    [SerializeField] private GameObject SecondObj;
    [SerializeField] private GameObject ThirdObj;
    protected override void InitializeState()
    {
        base.InitializeState();
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "Moao's Room") Hide();
        }
        else
        {
            if (SceneManager.GetActiveScene().name != "Monian's Room") Hide();
        }
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.WoodOpen);
    }
    protected override void InitializeInteracts()
    {
        //TODO
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[1].AddListener(SecondStage);
        OnInteracts[2].AddListener(ThirdStage);
    }

    private void FirstStage()
    {
        //TODO:每个阶段显示不同对应OBJ
    }
    private void SecondStage()
    {
        flagService.Reach("FLG_STAGE02_AO_RECORD_RETRIEVED");
    }
    private void ThirdStage()
    {
        
    }
}
