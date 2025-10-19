using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIMessenger : MonoBehaviour
{
    [Header("提示文本配置")]
    [SerializeField] private GameObject successText;
    [SerializeField] private GameObject failText;
    [SerializeField] private Transform tipParent;
    [SerializeField] private float showDuration = 2f;

    // 初始化
    public void Initialize()
    {
        if (successText == null) Debug.LogWarning("成功提示预制体未配置！");
        if (failText == null) Debug.LogWarning("失败提示预制体未配置！");
        if (tipParent == null) tipParent = FindObjectOfType<Canvas>().transform;
    }

    // 显示成功提示
    public void ShowSuccess(string message)
    {
        ShowTip(successText, message);
    }

    // 显示失败提示
    public void ShowFail(string message)
    {
        ShowTip(failText, message);
    }

    // 实例化提示文本并自动销毁
    private void ShowTip(GameObject prefab, string message)
    {
        if (prefab == null) return;

        GameObject tipObj = Instantiate(prefab, tipParent);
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