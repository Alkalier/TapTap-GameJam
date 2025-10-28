using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PartyPhoto : HotspotPackageItem
{
    int clickTime = 0;
    protected override void InitializeUses()
    {
        OnUses.Add(new UnityEngine.Events.UnityEvent());
        OnUses.Add(new UnityEngine.Events.UnityEvent());
        OnUses.Add(new UnityEngine.Events.UnityEvent());
        OnUses.Add(new UnityEngine.Events.UnityEvent());
        OnUses[0].AddListener(Click);
        OnUses[1].AddListener(Click);
        OnUses[2].AddListener(Click);
        OnUses[3].AddListener(Click);
        if (flagService.IsReached("FLG_STAGE04_PHOTO_CLICK01")) clickTime = 1;
        if (flagService.IsReached("FLG_STAGE04_PHOTO_CLICK02")) clickTime = 2;
        if (flagService.IsReached("FLG_STAGE04_PHOTO_CLICK03")) clickTime = 3;
        if (flagService.IsReached("FLG_STAGE04_PHOTO_CLICK04")) clickTime = 4;
    }
    private void Click()
    {
        clickTime++;
    }
    protected override void DisplayItemText()
    {
        base.DisplayItemText();
        switch(clickTime)
        {
            case 1:
                flagService.Reach("FLG_STAGE04_PHOTO_CLICK01");
                break;
            case 2:
                flagService.Reach("FLG_STAGE04_PHOTO_CLICK02");
                break;
            case 3:
                flagService.Reach("FLG_STAGE04_PHOTO_CLICK03");
                break;
            case 4:
                flagService.Reach("FLG_STAGE04_PHOTO_CLICK04");
                break;
        }
    }
}