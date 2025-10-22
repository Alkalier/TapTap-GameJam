using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class Paper1 : HotspotSceneItem
{
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
    }
    private void FirstStage()
    {
        if (!isPickable) return;
        PickUp();
        flagService.Reach("FLG_STAGE01_QI_PAPER1");
        if (packageService.GetItem("ITEM_PAPER_3") != null && packageService.GetItem("ITEM_PAPER_2") != null) 
        {
            packageService.DeleteItem(itemId);   
            packageService.DeleteItem("ITEM_PAPER_3");
            packageService.DeleteItem("ITEM_PAPER_2");
            packageService.AddItem("ITEM_KEY_BANANA_BACKPACK");
            flagService.Reach("FLG_STAGE01_PAPERS_COMBINED");
        }
    }
}
