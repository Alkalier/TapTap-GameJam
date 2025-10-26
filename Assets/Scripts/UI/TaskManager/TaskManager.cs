using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

// 任务管理类
public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }
    public GameObject taskSystemUI;
    public Transform taskGroup;
    public TaskUI taskUI;
    public List<Task> taskList = new List<Task>();
    private List<TaskUI> taskUIPool = new List<TaskUI>();
    private int taskUIPoolIndex = 0;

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

    void Start()
    {
        taskSystemUI.SetActive(false);
    }

    public void SetTaskSystemActive() => taskSystemUI.SetActive(true);
    

    private void Init()
    {
        if (taskUIPool.Count >= 5) return;
        for (int i = 0; i < 5; ++i)
        {
            GameObject go = Instantiate(taskUI.gameObject, taskGroup);
            taskUIPool.Add(go.GetComponent<TaskUI>());
            go.SetActive(false);
        }
        EventCenter.AddListener(GameEvents.OnFlagChanged, UpdateTaskText);
    }

    private void AddTask()
    {
        int currentStage = GameDataManager.GetCurrentGameStage();
        if (taskList[currentStage] == null || taskList[currentStage].flag == null) return;
        taskUIPool[taskUIPoolIndex].AddTask(taskList[currentStage]);
        taskUIPool[taskUIPoolIndex].gameObject.SetActive(true);
        taskUIPoolIndex++;
    }

    public void UpdateTaskTextWithClear()
    {
        foreach (var taskUI in taskUIPool)
        {
            taskUI.Clear();
            taskUI.gameObject.SetActive(false);
        }
        taskUIPoolIndex = 0;
        AddTask();
        UpdateTaskText();
    }

    // 更新任务显示文本的方法
    private void UpdateTaskText()
    {
        bool isTaskComplete = false;
        foreach (var taskUI in taskUIPool)
        {
            if (taskUI.task != null && taskUI.task.flag != null && taskUI.task.isCompleted == false
                && GameContext.Instance.FlagService.IsReached(taskUI.task.flag.FlagId))
            {
                taskUI.task.isCompleted = true;
                taskUI.isTaskComplete.gameObject.SetActive(true);

                if (taskUI.task.nextTaskIndex != -1)
                {
                    taskUIPool[taskUIPoolIndex].AddTask(taskList[taskUI.task.nextTaskIndex]);
                    taskUIPool[taskUIPoolIndex].gameObject.SetActive(true);
                    taskUIPoolIndex++;
                    isTaskComplete = true;
                }
            }
        }
        if (isTaskComplete) UpdateTaskText(); 
    }
}