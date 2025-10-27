using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class LivingRoomToMoao : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(ChangeToMoao);
    }
    private void ChangeToMoao()
    {
        SceneController.instance.LoadSceneWithLoading("Moao's Room");
        WwiseManager.PlaySfxOnly(WwiseEvents.OpenDoor);
    }
}
