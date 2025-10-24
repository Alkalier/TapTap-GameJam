using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Vase : HotspotSceneItem
{
    void Awake()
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
                    }
                    break;
                case 2:
                    if (SceneManager.GetActiveScene().name != "Li's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    break;
                case 3:
                    if (SceneManager.GetActiveScene().name != "Qi's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    break;
                case 4:
                    if (SceneManager.GetActiveScene().name != "Moao's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    break;
                case 5:
                    if (SceneManager.GetActiveScene().name != "Study")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    break;
            }
        }
        else
        {
            CanvasGroup canvasGroup;
            switch (GameDataManager.GetVaseState())
            {
                case 1:
                    if (SceneManager.GetActiveScene().name != "Li's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    else
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = true;
                    }       
                    break;
                case 2:
                    if (SceneManager.GetActiveScene().name != "Qi's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    else
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = true;
                    }       
                    break;
                case 3:
                    if (SceneManager.GetActiveScene().name != "Moao's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    else
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = true;
                    }       
                    break;
                case 4:
                    if (SceneManager.GetActiveScene().name != "Study")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    else
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = true;
                    }       
                    break;
                case 5:
                    if (SceneManager.GetActiveScene().name != "Monian's Room")
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = false;
                    }
                    else
                    {
                        if (GetComponent<CanvasGroup>() == null) gameObject.AddComponent<CanvasGroup>();
                        canvasGroup = GetComponent<CanvasGroup>();
                        canvasGroup.alpha = 0;
                        canvasGroup.interactable = true;
                    }       
                    break;
            }
            
        }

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
        }
        else
        {
            DOTweenUIUtility.UI_FadeIn(gameObject, 1);
            Debug.Log("放下花瓶！");
            GameDataManager.SetVaseInPackage(false);
            isDisplayText = false;
            
        }
    }

}
