using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIAP : MonoBehaviour
{
    // 用于显示当前行动点的 UI Text 组件
    public TextMeshProUGUI APText;
    // 用于显示最大行动点的 UI Text 组件

    private void OnEnable()
    {
        // 注册行动点变化事件的监听
        EventCenter.AddListener(GameEvents.OnActionPointChanged, UpdateAPUI);
        // 初始化显示
        UpdateAPUI();
    }

    private void OnDisable()
    {
        // 取消行动点变化事件的监听
        EventCenter.RemoveListener(GameEvents.OnActionPointChanged, UpdateAPUI);
    }

    // 更新行动点 UI 显示的方法
    public void UpdateAPUI()
    {
        // 获取当前行动点和最大行动点
        int currentAP = GameDataManager.GetCurrentAp();
        int maxAP = GameDataManager.GetMaxAp();

        // 更新当前行动点的 UI 显示
        if (APText != null)
        {
            APText.text = currentAP + "/" + maxAP;
        }
    }
}