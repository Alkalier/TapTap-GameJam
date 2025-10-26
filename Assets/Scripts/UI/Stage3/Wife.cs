using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Wife : HotspotSceneItem
{
    [SerializeField] private Sprite NormalImage;
    [SerializeField] private Sprite TalkingImage;
    [SerializeField] private Stage3Manager manager;
    private Image image;
    protected override void InitializeInteracts()
    {
        image = GetComponent<Image>() == null ? gameObject.AddComponent<Image>() : GetComponent<Image>();
        isDisplayText = false;
        isPickable = false;
        destoryOnPickup = false;
        scaleOnHover = false;
        OnInteracts[0].AddListener(FirstState);
    }
    private void FirstState()
    {
        image.sprite = TalkingImage;
        GameContext.Instance.DiaLogManager.StartDialog(127, ReachFlag, false);
    }
    private void ReachFlag()
    {
        image.sprite = NormalImage;
        flagService.Reach("FLG_STAGE03_JIAJIA_TALKED");

        if (flagService.IsReached("FLG_STAGE03_JIAJIA_TALKED")
            && flagService.IsReached("FLG_STAGE03_FRIEND_A_TALKED")
            && flagService.IsReached("FLG_STAGE03_FRIEND_B_TALKED")
            && flagService.IsReached("FLG_STAGE03_FRIEND_C_TALKED"))
        {
            flagService.Reach("FLG_STAGE03_ALL_DIALOGUES_DONE");
            manager.EnterPhoto();
        }
        isInteractable = false;
    }

    private void EnterPhoto()
    {
        
    }
}