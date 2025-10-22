using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button StartButton;
    [SerializeField] private Button LoadButton;
    [SerializeField] private Button EndButton;
    private FlagService flagService;

    public void Awake()
    {
        flagService = GameContext.Instance.FlagService;
    }
    public void Start()
    {
        StartButton.onClick?.AddListener(StartGame);
        //TODO:Load操作
        EndButton.onClick?.AddListener(EndGame);
    }
    public void OnDisable()
    {
        StartButton.onClick?.RemoveAllListeners();
        LoadButton.onClick?.RemoveAllListeners();
        EndButton.onClick?.RemoveAllListeners();
        
    }
    public void StartGame()
    {
        flagService.Reach("FLG_STAGE01_ENTERED");
        SceneController.instance.LoadSceneDirect("Monian's Room");
    }
    public void EndGame()
    {
        Application.Quit();
    }
}
