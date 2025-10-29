using System;
using UnityEngine;
using UnityEngine.UI;

public class EscUI : MonoBehaviour
{
    public Button yesButton;
    public Button noButton;

    void Awake()
    {
        yesButton.onClick.AddListener(() =>
        {
            SceneController.instance.LoadSceneWithLoading("Menu");
            GameDataManager.isMusic = false;
            gameObject.SetActive(false);
        });
        noButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }
    

}