using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

// 任务管理类
public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }
    private List<Task> tasks = new List<Task>();
    [SerializeField] private Text taskText; // 用于显示任务信息的 UI Text 组件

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
    }

    // 添加任务的方法
    public void AddTask(Task newTask)
    {
        tasks.Add(newTask);
        UpdateTaskText();
    }

    // 完成任务的方法
    public void CompleteTask(Task taskToComplete)
    {
        foreach (Task task in tasks)
        {
            if (task == taskToComplete)
            {
                task.isCompleted = true;
                break;
            }
        }
        // 完成任务后，隐藏文本提示
        HideTaskText();
    }

    // 更新任务显示文本的方法
    private void UpdateTaskText()
    {
        string text = "";
        foreach (Task task in tasks)
        {
            string completedMark = task.isCompleted ? "[已完成]" : "[未完成]";
            text += completedMark + task.taskName + "\n";
        }
        if (taskText != null)
        {
            taskText.text = text;
            taskText.gameObject.SetActive(true); // 确保添加任务时文本可见
        }
    }

    // 隐藏任务文本提示的方法
    private void HideTaskText()
    {
        if (taskText != null)
        {
            taskText.gameObject.SetActive(false);
        }
    }
}