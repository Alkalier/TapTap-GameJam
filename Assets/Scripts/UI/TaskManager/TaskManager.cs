using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

// 任务管理类
public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }
    public GameObject taskSystemUI;
    public TaskUI taskUI;
    public List<Task> taskList = new List<Task>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        Init();
    }

    // void Start()
    // {
    //     taskSystemUI.SetActive(false);
    // }

    public void SetTaskSystemActive() => taskSystemUI.SetActive(true);
    
    public void UpdateTaskTextWithClear()
    {
        if (GameStateManager.Instance.GetCurrentGameState() > 2)
        {
            taskUI.gameObject.SetActive(false);
            return;
        }
        foreach (var task in taskList) task.Clear();
        AddTask();
        UpdateTaskText();
    }

    private void Init()
    {
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateTaskText);
    }

    private void AddTask()
    {
        int currentStage = GameStateManager.Instance.GetCurrentGameState() - 1;
        Debug.Log($"当前阶段为{currentStage}");
        if (taskList[currentStage] == null || taskList[currentStage].flag == null) return;
        taskUI.task = taskList[currentStage];
    }

    // 更新任务显示文本的方法
    private void UpdateTaskText()
    {
        bool isTaskComplete = false;
        taskUI.taskDescription.text = taskUI.task.taskDescription;
        if (taskUI.task != null && taskUI.task.flag != null && taskUI.task.isCompleted == false
            && GameContext.Instance.FlagService.IsReached(taskUI.task.flag.FlagId))
        {
            taskUI.task.isCompleted = true;
            if (taskUI.task.nextTaskIndex != -1)
            {
                isTaskComplete = true;
                taskUI.task = taskList[taskUI.task.nextTaskIndex];
                WwiseManager.Play(WwiseEvents.Task);
            }
        }
        if (isTaskComplete) UpdateTaskText(); 
    }
}