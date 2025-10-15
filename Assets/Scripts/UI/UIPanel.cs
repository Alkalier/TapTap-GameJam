using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class UIPanel : MonoBehaviour 
{
    public enum PanelType
    {
        StartMenu,
        Loading,
        Dialog,
        GameHUD,
        Settings,
    }

    [Header("Ãæ°åÅäÖÃ")]
    public PanelType panelType;
    public bool isGlobal = false;

    public virtual void Init() { }

    public virtual void OnShow() => gameObject.SetActive(true);

    public virtual void OnHide() => gameObject.SetActive(false);

    protected virtual void OnDestroy() { }
    
}
