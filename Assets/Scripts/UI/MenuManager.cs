using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button StartButton;
    [SerializeField] private Button LoadButton;
    [SerializeField] private Button EndButton;
    [SerializeField] private Button SettingButton;
    [SerializeField] private Image Black;
    [SerializeField] private float blackImageFadeoutDuration;
    [SerializeField] private GameObject setUI;
    private ItemService itemService;
    private FlagService flagService;
    public void Awake()
    {
        flagService = GameContext.Instance.FlagService;
        itemService = GameContext.Instance.ItemService;
    }
    public void Start()
    {
        StartButton.onClick?.AddListener(StartGame);
        LoadButton.onClick?.AddListener(LoadGame);
        EndButton.onClick?.AddListener(EndGame);
        SettingButton.onClick?.AddListener(OpeningSetting);
        Black.gameObject.SetActive(false);

        // 隐藏UI
        GameContext.Instance.packageIcon.SetActive(false);
        GameContext.Instance.packageUI.gameObject.SetActive(false);
        GameContext.Instance.apUI.gameObject.SetActive(false);
        TaskManager.Instance.taskUI.gameObject.SetActive(false);
        GameContext.Instance.DiaLogManager.dialogUI.gameObject.SetActive(false);

        WwiseManager.SetVolume(WwiseSoundSwitch.TotalVolume, 100);
        WwiseManager.SetVolume(WwiseSoundSwitch.SFXVolume, 100);
        WwiseManager.SetVolume(WwiseSoundSwitch.MusicVolume, 100);
        if (PlayerPrefs.GetInt("FLG_GAME_FINISHED") == 0)
        {
            if(GameDataManager.isMusic)
            {
                WwiseManager.ChangeBGM(WwiseEvents.Music_MusicBox, 3);
                return;
            }
            WwiseManager.StopAll();
            WwiseManager.Play(WwiseEvents.Music_Playlist);
            GameDataManager.isMusic = true;
            
        }
        else if(PlayerPrefs.GetInt("FLG_GAME_FINISHED") == 1)
        {
            if (!flagService.IsReached("FLG_STAGE04_COMPLETED"))
            {

                WwiseManager.StopAll();
                WwiseManager.Play(WwiseEvents.Music_MusicBox);
                GameDataManager.isMusic = true;
            }
            else
            {
                WwiseManager.ChangeBGM(WwiseEvents.Music_MusicBox, 3);
                DOTweenUIUtility.UI_FadeOut(Black.gameObject, blackImageFadeoutDuration);
                return;
            }
        }
    }
    public void OnDisable()
    {
        StartButton.onClick?.RemoveAllListeners();
        LoadButton.onClick?.RemoveAllListeners();
        EndButton.onClick?.RemoveAllListeners();
        EndButton.onClick?.RemoveAllListeners();
    }
    public void LoadGame()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        SaveLoadService.LoadAutoSave();
        
        if (GameStateManager.Instance.GetCurrentGameState() == 1
            || GameStateManager.Instance.GetCurrentGameState() == 2)
            WwiseManager.ChangeBGM(WwiseEvents.Music_Daily, 1.5f);
        else if (GameStateManager.Instance.GetCurrentGameState() == 3)
            WwiseManager.ChangeBGM(WwiseEvents.Music_Warm, 1.5f);
        else if (GameStateManager.Instance.GetCurrentGameState() == 4)
            WwiseManager.ChangeBGM(WwiseEvents.Music_Broken, 1.5f);
    }
    public void StartGame()
    {
        flagService.ResetAll();
        itemService.ReloadItems();
        GameStateManager.Instance.SetCurrentGameState(1);
        flagService.Reach("FLG_STAGE01_ENTERED");

        WwiseManager.Play(WwiseEvents.ButtonClick);
        WwiseManager.ChangeBGM(WwiseEvents.Music_Daily, 1.5f);
        SceneController.instance.LoadSceneWithLoading("Monian's Room");
    }
    public void EndGame()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        Application.Quit();
    }

    public void OpeningSetting()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        setUI.gameObject.SetActive(true);
    }
}
