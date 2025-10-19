using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance { get; private set; }

    private List<UITask> tasks = new List<UITask>();
    [SerializeField] private Text taskText;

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

    /// <summary>
    /// 向任务列表中添加一个新任务，并更新任务文本显示。
    /// </summary>
    /// <param name="task">要添加的任务对象</param>
    public void AddTask(UITask task)
    {
        tasks.Add(task);
        UpdateTaskText();
    }

    /// <summary>
    /// 根据任务名称查找任务，并将其标记为已完成，然后更新任务文本显示。
    /// </summary>
    /// <param name="taskName">要完成的任务名称</param>
    public void CompleteTask(string taskName)
    {
        foreach (UITask task in tasks)
        {
            if (task.taskName == taskName)
            {
                task.isCompleted = true;
                break;
            }
        }
        UpdateTaskText();
    }

    /// <summary>
    /// 根据当前任务列表更新任务文本的显示内容。
    /// 遍历所有任务，将任务名称、描述和完成状态拼接成字符串并显示在UI Text组件上。
    /// </summary>
    private void UpdateTaskText()
    {
        string text = "";
        foreach (UITask task in tasks)
        {
            string completedMark = task.isCompleted ? "[已完成]" : "[未完成]";
            text += completedMark + task.taskName + ": " + task.taskDescription + "\n";
        }
        if (taskText != null)
        {
            taskText.text = text;
        }
    }
}