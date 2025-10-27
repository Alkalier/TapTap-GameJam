using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskUI : MonoBehaviour
{
    public TextMeshProUGUI taskDescription;
    public Task task;

    public void Clear()
    {
        task.isCompleted = false;
        taskDescription.text = "";
        task = null;
    }

    public void AddTask(Task _task)
    {
        taskDescription.text = _task.taskDescription;
        task = _task;
    }
}


