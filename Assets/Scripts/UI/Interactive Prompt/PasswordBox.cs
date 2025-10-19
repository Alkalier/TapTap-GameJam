using UnityEngine;

public class PasswordBoxInteraction : MonoBehaviour
{
    private UIMessenger uiMessenger;

    void Start()
    {
        uiMessenger = FindObjectOfType<UIMessenger>();
    }

    void OnMouseDown()
    {
        // 显示“需要一个四位密码”UI 提示
        uiMessenger.ShowTip("需要一个四位密码。");
    }
}