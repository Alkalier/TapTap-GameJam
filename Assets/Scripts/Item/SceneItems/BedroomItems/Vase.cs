using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Vase : HotspotSceneItem
{
    protected override void Start()
    {
        base.Start();
        VaseOption();
    }

    protected override void UpdateInteractState()
    {
        base.UpdateInteractState();
        VaseOption();
    }
    protected override void Init()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        InitializeInteracts();
        InitializeState();
    }
    protected override void OnDisable()
    {
        cursorService.SetCursor(lastCursorType);
        foreach(var events in OnInteracts)
        {
            events.RemoveAllListeners();
        }
    }
    protected override void UpdateState()
    {
        base.UpdateState();
        VaseOption();
        
    }
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstState);
    }
    
    private void FirstState()
    {
        if (GameStateManager.Instance.GetCurrentGameState() != 2) return;
        //TODO:拾取到背包中
        if (!GameDataManager.IsVaseInPackage())
        {
            PickUp();
            Debug.Log("拾取花瓶！");
            GameDataManager.SetVaseInPackage(true);
            isDisplayText = true;
            isInteractable = false;
            WwiseManager.PlaySfxOnly(WwiseEvents.VaseUp);
        }
        else
        {
            DOTweenUIUtility.UI_FadeIn(gameObject, 1);
            Debug.Log("放下花瓶！");
            GameDataManager.SetVaseInPackage(false);
            isDisplayText = false;
            WwiseManager.PlaySfxOnly(WwiseEvents.VaseDown);
            
        }
    }
    private void VaseOption()
    {
        if (!GameDataManager.IsVaseInPackage())
        {
            CanvasGroup canvasGroup;
            switch (GameDataManager.GetVaseState())
            {
                case 1:
                    if (SceneManager.GetActiveScene().name != "Monian's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 2:
                    if (SceneManager.GetActiveScene().name != "Li's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 3:
                    if (SceneManager.GetActiveScene().name != "Qi's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 4:
                    if (SceneManager.GetActiveScene().name != "Moao's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 5:
                    if (SceneManager.GetActiveScene().name != "Study")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
            }
        }
        else
        {
            CanvasGroup canvasGroup;

            if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0;

            switch (GameDataManager.GetVaseState())
            {
                case 1:
                    if (SceneManager.GetActiveScene().name != "Li's Room")
                    {
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 2:
                    if (SceneManager.GetActiveScene().name != "Qi's Room")
                    {
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 3:
                    if (SceneManager.GetActiveScene().name != "Moao's Room")
                    {
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 4:
                    if (SceneManager.GetActiveScene().name != "Study")
                    {
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
                case 5:
                    if (SceneManager.GetActiveScene().name != "Monian's Room")
                    {
                        canvasGroup.interactable = false;
                        isInteractable = false;
                    }
                    break;
            }

        }
        Debug.Log(GameDataManager.GetVaseState());
        
        if(flagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            isInteractable = false;
        }
        
    }
}
