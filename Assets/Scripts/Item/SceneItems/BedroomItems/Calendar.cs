using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Calendar : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
        OnInteracts[1].AddListener(SecondState);
        OnInteracts[2].AddListener(ThirdState);
        AfterStateChange.AddListener(SetInteract);
        
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Page);
    }

    protected override void UpdateState()
    {
        base.UpdateState();
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            Hide();
            isInteractable = false;
        }
    }
    private void FirstState()
    {
        //TODO:显示特写图片（正常版本）
        
        flagService.Reach("FLG_STAGE01_TASK_FIND_EXIT");
        flagService.Reach("FLG_STAGE01_BEDROOM_CALENDAR");
        WwiseManager.Play(WwiseEvents.Book);
        TaskManager.Instance.taskUI.gameObject.SetActive(true);
        GameContext.Instance.apUI.gameObject.SetActive(true);
        TaskManager.Instance.UpdateTaskTextWithClear();
    }
    private void SecondState()
    {
        //TODO:显示特写图片（数字乱码版本）
        WwiseManager.Play(WwiseEvents.Book);
    }
    private void ThirdState()
    {
        
        WwiseManager.Play(WwiseEvents.Book);
    }
    private void SetInteract()
    {
        if(currentState == 2)
        {
            isInteractable = false;
        }
    }
}
