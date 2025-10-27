using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LivingRoomToStudy : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToStudy);
    }
    private void ChangeToStudy()
    {
        SceneController.instance.LoadSceneWithLoading("Study");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
