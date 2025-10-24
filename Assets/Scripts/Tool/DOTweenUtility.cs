using UnityEngine;
using DG.Tweening;

/// <summary>
/// DoTween UI动画静态工具类
/// 包含：正向（移动+淡入）、反向（移动回起始+淡出）动画
/// </summary>
public static class DOTweenUIUtility
{
    #region 正向动画：UI从起始位置移动到目标位置 + 淡入
    /// <summary>
    /// UI物体移动+淡入动画
    /// </summary>
    /// <param name="targetUI">需要动画的UI物体（需挂载RectTransform）</param>
    /// <param name="startPosTrans">动画起始位置（最终会回到这里的反向动画）</param>
    /// <param name="endPosTrans">动画目标位置（正向动画的终点）</param>
    /// <param name="duration">动画总时长（默认2秒）</param>
    public static void UI_MoveAndFadeIn(GameObject targetUI, 
                                        RectTransform startPosTrans, 
                                        RectTransform endPosTrans, 
                                        float duration = 2f)
    {
        // 基础空引用校验
        if (!CheckNullReference(targetUI, startPosTrans, endPosTrans)) return;

        // 获取核心组件
        RectTransform targetRect = targetUI.GetComponent<RectTransform>();
        CanvasGroup targetCG = GetOrAddCanvasGroup(targetUI);

        // 初始状态：起始位置 + 完全透明 + 禁止交互
        targetRect.anchoredPosition = startPosTrans.anchoredPosition;
        targetCG.alpha = 0f;
        targetCG.interactable = false;
        targetUI.SetActive(true); // 确保UI是显示状态（避免动画看不见）

        // 组合动画：同步执行移动和淡入
        Sequence sequence = DOTween.Sequence();
        // 移动到目标位置（缓动：先快后慢，自然入场）
        sequence.Join(targetRect.DOAnchorPos(endPosTrans.anchoredPosition, duration)
                                .SetEase(Ease.OutQuad))
        // 淡入到不透明（匀速）
                .Join(DOTween.To(() => targetCG.alpha, val => targetCG.alpha = val, 1f, duration)
                                .SetEase(Ease.Linear))
        // 动画完成：恢复交互
                .OnComplete(() => targetCG.interactable = true);
    }
    #endregion

    #region 反向动画：UI从目标位置移动回起始位置 + 淡出
    /// <summary>
    /// UI物体移动回起始位置 + 淡出动画（正向动画的反向）
    /// </summary>
    /// <param name="targetUI">需要动画的UI物体（需挂载RectTransform）</param>
    /// <param name="startPosTrans">要回到的起始位置（与正向动画的startPosTrans一致）</param>
    /// <param name="currentEndPosTrans">当前UI所在的目标位置（正向动画的endPosTrans）</param>
    /// <param name="duration">动画总时长（默认2秒，建议与正向一致）</param>
    /// <param name="hideAfterAnim">动画结束后是否自动隐藏UI（默认true，避免残留）</param>
    public static void UI_MoveBackAndFadeOut(GameObject targetUI, 
                                             RectTransform startPosTrans, 
                                             RectTransform currentEndPosTrans, 
                                             float duration = 2f, 
                                             bool hideAfterAnim = true)
    {
        // 基础空引用校验
        if (!CheckNullReference(targetUI, startPosTrans, currentEndPosTrans)) return;

        // 获取核心组件
        RectTransform targetRect = targetUI.GetComponent<RectTransform>();
        CanvasGroup targetCG = GetOrAddCanvasGroup(targetUI);

        // 初始状态：当前目标位置 + 完全不透明 + 禁止交互（避免动画中误触）
        targetRect.anchoredPosition = currentEndPosTrans.anchoredPosition;
        targetCG.alpha = 1f;
        targetCG.interactable = false;

        // 组合动画：同步执行“移动回起始位置”和“淡出”
        Sequence sequence = DOTween.Sequence();
        // 移动回起始位置（缓动：先慢后快，自然退场）
        sequence.Join(targetRect.DOAnchorPos(startPosTrans.anchoredPosition, duration)
                                .SetEase(Ease.InQuad))
        // 淡出到完全透明（匀速）
                .Join(DOTween.To(() => targetCG.alpha, val => targetCG.alpha = val, 0f, duration)
                                .SetEase(Ease.Linear))
        // 动画完成：根据需求隐藏UI
                .OnComplete(() => 
                {
                    if (hideAfterAnim)
                    {
                        targetUI.SetActive(false);
                    }
                });
    }
    #endregion

    #region 工具辅助方法（内部复用，减少重复代码）
    /// <summary>
    /// 统一空引用校验（返回false表示有null，动画不执行）
    /// </summary>
    private static bool CheckNullReference(GameObject targetUI, RectTransform trans1, RectTransform trans2)
    {
        if (targetUI == null)
        {
            Debug.LogError("DOTweenUIUtility Error：目标UI物体（targetUI）不能为null！");
            return false;
        }
        if (trans1 == null)
        {
            Debug.LogError("DOTweenUIUtility Error：传入的RectTransform（trans1）不能为null！");
            return false;
        }
        if (trans2 == null)
        {
            Debug.LogError("DOTweenUIUtility Error：传入的RectTransform（trans2）不能为null！");
            return false;
        }
        return true;
    }

    /// <summary>
    /// 获取UI物体的CanvasGroup，没有则自动添加（避免重复代码）
    /// </summary>
    private static CanvasGroup GetOrAddCanvasGroup(GameObject targetUI)
    {
        CanvasGroup cg = targetUI.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = targetUI.AddComponent<CanvasGroup>();
        }
        return cg;
    }
    #endregion

    
}