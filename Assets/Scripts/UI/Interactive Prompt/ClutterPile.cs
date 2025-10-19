using UnityEngine;

public class ClutterPileInteraction : MonoBehaviour
{
    private UIMessenger uiMessenger;

    void Start()
    {
        uiMessenger = FindObjectOfType<UIMessenger>();
    }

    void OnMouseDown()
    {
        // 显示“很多东西，不知道为什么放在这里...”文本
        uiMessenger.ShowTip("很多东西，不知道为什么放在这里，看上去没有有用的东西");
    }
}