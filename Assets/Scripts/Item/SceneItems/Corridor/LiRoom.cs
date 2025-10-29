using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LiRoom : NormalSceneItem
{
    public Sprite imageSp;
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToLi);

        if (flagService.IsReached("FLG_STAGE03_COMPLETED"))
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
    private void ChangeToLi()
    {
        SceneController.instance.LoadSceneWithLoading("Li's Room");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
