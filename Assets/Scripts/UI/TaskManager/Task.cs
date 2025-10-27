using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Task
{
    public string taskDescription;
    public bool isCompleted = false;
    public Flag flag;
    public int nextTaskIndex = -1;

    public void Clear() => isCompleted = false;
}


