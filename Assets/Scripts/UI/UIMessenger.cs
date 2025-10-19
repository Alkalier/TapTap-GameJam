using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIMessenger : MonoBehaviour
{
    [Header("提示文本配置")]
    [SerializeField] private GameObject tipPrefab;
    [SerializeField] private Transform tipParent;
    [SerializeField] private float showDuration = 2f;

    // 初始化
    public void Initialize()
    {
        if (tipPrefab == null) Debug.LogWarning("提示文本预制体未配置！");
        if (tipParent == null) tipParent = FindObjectOfType<Canvas>().transform;
    }

    // 显示提示文本
    public void ShowTip(string message)
    {
        if (tipPrefab == null) return;

        GameObject tipObj = Instantiate(tipPrefab, tipParent);
        Text tipText = tipObj.GetComponent<Text>();
        if (tipText != null) tipText.text = message;

        StartCoroutine(DestroyAfterDelay(tipObj, showDuration));
    }

    // 延迟销毁
    private IEnumerator DestroyAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(obj);
    }
}