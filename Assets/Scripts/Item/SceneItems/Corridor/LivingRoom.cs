using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LivingRoom : NormalSceneItem
{
    public Sprite imageSp;
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToLivingRoom);
        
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
    private void ChangeToLivingRoom()
    {
        SpecialCameraManager.instance.ChangeCameraWithBlurEffect("客厅");
        WwiseManager.PlaySfxOnly(WwiseEvents.DownStairs);
    }
}
