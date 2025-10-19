using UnityEngine;

public class Wardrobe : MonoBehaviour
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
            uiMessenger.ShowTip("一些不好看的旧衣服，不适合聚会。");
        }
    }
}