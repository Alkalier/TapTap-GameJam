using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIMessengerManager : MonoBehaviour
{
    public static UIMessengerManager Instance { get; private set; }

    [Header("失败文本配置")]
    [SerializeField] private Text failTextTemplate;
    [SerializeField] private Transform failTextParent;
    [SerializeField] private float defaultDuration = 2f;

    [Header("成功文本配置")]
    [SerializeField] private Text successTextTemplate;
    [SerializeField] private Transform successTextParent;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if(successTextParent == null)
        {
            successTextParent = failTextParent;
        }
    }

    public void ShowFailText(string failMessage, float duration = -1f, System.Action onComplete = null)
    {
        if (string.IsNullOrEmpty(failMessage))
        {
            Debug.LogWarning("失败信息为空，无法显示！");
            return;
        }

        // 若未指定时长，使用默认值
        if (duration < 0)
        {
            duration = defaultDuration;
        }

        duration = GetValidDuration(duration);
        Text newText = CreateText(failTextTemplate, failTextParent, failMessage);
        StartCoroutine(HideTextCoroutine(newText.gameObject, duration, onComplete));

        // 启动协程，控制文本显示时长后隐藏/销毁
        StartCoroutine(HideTextCoroutine(newText.gameObject, duration, onComplete));
    }

    public void ShowSuccessText(string successMessage, float duration = -1f, System.Action onComplete = null)
    {
        if (string.IsNullOrEmpty(successMessage))
        {
            Debug.LogWarning("成功信息为空，无法显示！");
            return;
        }

        duration = GetValidDuration(duration);
        Text newText = CreateText(successTextTemplate, successTextParent, successMessage);
        StartCoroutine(HideTextCoroutine(newText.gameObject, duration, onComplete));
    }

    private IEnumerator HideTextCoroutine(GameObject textObj, float duration, System.Action onComplete)
    {
        yield return new WaitForSeconds(duration);
        Destroy(textObj);
        onComplete?.Invoke();
    }

    // 获取有效时长（处理默认值）
    private float GetValidDuration(float duration)
    {
        return duration < 0 ? defaultDuration : duration;
    }

    // 创建文本实例
    private Text CreateText(Text template, Transform parent, string message)
    {
        if (template == null)
        {
            Debug.LogError("文本模板未设置！请在Inspector中配置。");
            return null;
        }

        Text newText = Instantiate(template, parent);
        newText.gameObject.SetActive(true);
        newText.text = message;
        return newText;
    }

    public static void ShowFail(string failMessage, float duration = -1f, System.Action onComplete = null)
    {
        if (Instance == null)
        {
            Debug.LogError("UIMessageManager 未初始化！请确保场景中存在该组件。");
            return;
        }
        Instance.ShowFailText(failMessage, duration, onComplete);
    }

    public static void ShowSuccess(string successMessage, float duration = -1f, System.Action onComplete = null)
    {
        if (Instance == null)
        {
            Debug.LogError("UIFailTipPanel 未初始化！请确保场景中存在该组件。");
            return;
        }
        Instance.ShowSuccessText(successMessage, duration, onComplete);
    }
}
