using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button StartButton;
    [SerializeField] private Button LoadButton;
    [SerializeField] private Button EndButton;
    [SerializeField] private SaveLoadUI saveLoadUI;
    [SerializeField] private Image Black;
    [SerializeField] private float blackImageFadeoutDuration;
    private FlagService flagService;
    public void Awake()
    {
        flagService = GameContext.Instance.FlagService;
    }
    public void Start()
    {
        StartButton.onClick?.AddListener(StartGame);
        LoadButton.onClick?.AddListener(LoadGame);
        EndButton.onClick?.AddListener(EndGame);
        Black.gameObject.SetActive(false);
        WwiseManager.SetVolume(WwiseSoundSwitch.TotalVolume, 100);
        WwiseManager.SetVolume(WwiseSoundSwitch.SFXVolume, 100);
        WwiseManager.SetVolume(WwiseSoundSwitch.MusicVolume, 100);
        if (PlayerPrefs.GetInt("FLG_GAME_FINISHED") == 0)
        {
            WwiseManager.StopAll();
            //TODO:播放菜单音乐
        }
        else if(PlayerPrefs.GetInt("FLG_GAME_FINISHED") == 1)
        {
            if(!flagService.IsReached("FLG_STAGE04_COMPLETED"))
            {
                WwiseManager.StopAll();
                //TODO:播放八音盒音乐
                DOTweenUIUtility.UI_FadeOut(Black.gameObject, blackImageFadeoutDuration);
            }
        }
    }
    public void OnDisable()
    {
        StartButton.onClick?.RemoveAllListeners();
        LoadButton.onClick?.RemoveAllListeners();
        EndButton.onClick?.RemoveAllListeners();

    }
    public void LoadGame()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        SaveLoadService.LoadAutoSave();     
    }
    public void StartGame()
    {
        flagService.ResetAll();
        GameStateManager.Instance.SetCurrentGameState(1);
        flagService.Reach("FLG_STAGE01_ENTERED");

        WwiseManager.Play(WwiseEvents.ButtonClick);

        SceneController.instance.LoadSceneWithLoading("Monian's Room");
    }
    public void EndGame()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        Application.Quit();
    }
}
