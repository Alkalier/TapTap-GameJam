using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIStartMenu : UIPanel
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button settingButton;

    public override void Init() 
    {
        base.Init();
        startButton.onClick.AddListener(OnStartGame);
        quitButton.onClick.AddListener(OnQuitGame);
    }

    private void OnStartGame()
    {
        SceneController.instance.LoadSceneWithLoading("");
        OnHide();
    }

    private void OnSetting() 
    {

    }

    private void OnQuitGame() 
    {
        SceneController.instance.QuitGame();
    }

    protected override void OnDestroy() 
    { 
        base.OnDestroy(); 
        startButton.onClick.RemoveListener(OnStartGame);
        quitButton.onClick.RemoveListener(OnQuitGame);
        settingButton.onClick.RemoveListener(OnSetting);
    }
}
