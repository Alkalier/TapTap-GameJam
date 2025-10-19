using UnityEngine;

public class Vase : MonoBehaviour
{
    private UIMessenger uiMessenger;

    void Start()
    {
        uiMessenger = FindObjectOfType<UIMessenger>();
    }

    void OnMouseDown()
    {
        if (uiMessenger != null)
        {
            uiMessenger.ShowTip("一个插满花的花瓶");
        }
    }
}