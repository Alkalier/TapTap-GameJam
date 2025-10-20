using UnityEngine;

[System.Serializable]
public class Task
{

    public string taskName;
    public string taskDescription;
    public bool isCompleted;

    public Task(string name)
    {
        taskName = name;
        isCompleted = false;
    }

}

