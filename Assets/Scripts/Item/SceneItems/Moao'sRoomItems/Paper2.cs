using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Paper2 : HotspotSceneItem
{
    void Awake()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        gameObject.SetActive(false);
    }
    protected override void InitializeInteracts()
    {
        
    }
    public void InitOnInteracts()
    {
    }
    
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Pagesoft);
    }
    private void FirstStage()
    {
        if (!isPickable) return;
        cursorService.SetCursor(lastCursorType);
        flagService.Reach("FLG_STAGE01_AO_PAPER2");
        PickUp();
        if (packageService.GetItem("ITEM_PAPER_1") != null && packageService.GetItem("ITEM_PAPER_3") != null)
        {
            packageService.DeleteItem(itemId);
            packageService.DeleteItem("ITEM_PAPER_1");
            packageService.DeleteItem("ITEM_PAPER_3");
            packageService.AddItem("ITEM_KEY_BANANA");
            flagService.Reach("FLG_STAGE01_PAPERS_COMBINED");
            WwiseManager.Play(WwiseEvents.Key);
        }
    }
    protected override void OnDisable()
    {
        
    }
    void OnDestroy()
    {
        OnInteracts.Clear();
    }
}