using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QiRoom : NormalSceneItem
{
    public Sprite imageSp;
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToQi);
        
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
    private void ChangeToQi()
    {
        SceneController.instance.LoadSceneWithLoading("Qi's Room");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
