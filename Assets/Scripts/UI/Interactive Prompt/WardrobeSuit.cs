using UnityEngine;

public class WardrobeSuit : MonoBehaviour
{
    private DiaLogManager dialogManager;
    private UIMessenger uiMessenger;

    void Start()
    {
        dialogManager = FindObjectOfType<DiaLogManager>();
        uiMessenger = FindObjectOfType<UIMessenger>();
    }

    void OnMouseDown()
    {
        // 显示对话
        dialogManager.StartDialog(dialogManager.dialogDataFile, 2);
    }
}