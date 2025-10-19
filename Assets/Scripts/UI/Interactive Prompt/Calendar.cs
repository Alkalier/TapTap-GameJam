using UnityEngine;

public class Calendar : MonoBehaviour
{
    private DiaLogManager dialogManager;
    private TaskManager taskManager;
    private UIAP actionPointUI;

    void Start()
    {
        // 查找场景中的系统实例
        dialogManager = FindObjectOfType<DiaLogManager>();
        taskManager = FindObjectOfType<TaskManager>();
        actionPointUI = FindObjectOfType<UIAP>();
    }

    void OnMouseDown() // 鼠标点击交互
    {
        // 1. 显示日历特写对话
        dialogManager.StartDialog(dialogManager.dialogDataFile, 1);

        // 2. 发布UI任务：找到出门的办法
        UITask findWayOutTask = new UITask
        {
            taskName = "找到出门的办法",
            taskDescription = "探索卧室，寻找离开的线索。"
        };
        taskManager.AddTask(findWayOutTask);

        // 3. 更新行动点为12
        GameDataManager.SetCurrentAp(12);
    }
}