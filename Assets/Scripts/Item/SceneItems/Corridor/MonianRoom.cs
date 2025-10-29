using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonianRoom : NormalSceneItem
{
    public Sprite imageSp;
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToMonian);
        
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
            Image image = GetComponent<Image>();
            image.sprite = imageSp;
        }
    }
    protected override void InitState()
    {
        base.InitState();
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    private void ChangeToMonian()
    {
        SceneController.instance.LoadSceneWithLoading("Monian's Room");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
