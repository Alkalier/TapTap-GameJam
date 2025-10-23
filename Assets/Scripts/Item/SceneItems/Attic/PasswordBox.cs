using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PasswordBox : HotspotSceneItem
{
    [SerializeField] private GameObject passwordBoxBefore;
    [SerializeField] private GameObject passwordBoxAfter;
    [SerializeField] private PasswordUI passwordUI;
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts.Add(new UnityEngine.Events.UnityEvent());
        OnInteracts[0].AddListener(ShowPasswordBoxBefore);
        OnInteracts[1].AddListener(ShowPasswordBoxAfter);
    }
    private void ShowPasswordBoxBefore()
    {
        flagService.Reach("FLG_STAGE01_ATTIC_PASSWORDBOX_CLICK");
        //TODO:未破解的密码盒特写出现
        passwordUI.gameObject.SetActive(true);
    }
    private void ShowPasswordBoxAfter()
    {
        //TODO:已破解的密码盒特写出现
    }
    
}
