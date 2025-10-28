using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MemorialPhoto : HotspotSceneItem
{
    [SerializeField] private GameObject FirstPhoto;
    [SerializeField] private GameObject SecondPhoto;
    
    public void Awake()
    {
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "Study") Hide();
        }
        else
        {
            if(SceneManager.GetActiveScene().name != "Qi's Room") Hide();
        }
    }
    protected override void InitializeInteracts()
    {
        //TODO
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
        OnInteracts[0].AddListener(SecondState);
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Text);
    }

    private void FirstState()
    {
        //TODO:显示特写图片（正常版本）


    }
    
    private void SecondState()
    {
        //TODO:显示特写图片(第二版)
        if (flagService.IsReached("FLG_STAGE02_STUDY_PHOTO_REVIEW")) return;
        flagService.Reach("FLG_STAGE02_STUDY_PHOTO_REVIEW");
    }
}
