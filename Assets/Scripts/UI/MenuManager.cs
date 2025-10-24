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
    [SerializeField] private RectTransform start;
    [SerializeField] private RectTransform end;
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
        WwiseManager.SetVolume(WwiseSoundSwitch.TotalVolume, 100);
        WwiseManager.SetVolume(WwiseSoundSwitch.SFXVolume, 100);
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
        //TODO:Load操作
    }
    public void StartGame()
    {
        flagService.ResetAll();
        GameStateManager.Instance.SetCurrentGameState(1);
        flagService.Reach("FLG_STAGE01_ENTERED");

        WwiseManager.Play(WwiseEvents.ButtonClick);
        SaveLoadService.StageSave(GameStateManager.Instance.GetCurrentGameState(), "一阶段存档");
        
        SceneController.instance.LoadSceneDirect("Monian's Room");
    }
    public void EndGame()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        Application.Quit();
    }
}
