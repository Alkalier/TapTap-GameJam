using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

[System.Serializable]
public class RadioStation
{
    public string stationName;
    public int targetIntegerPart;    // 目标整数部分
    public int targetDecimalPart;    // 目标小数部分
}

// 新增：用于标识当前计时的目标频率（替代ref参数）
public enum TargetType
{
    First,  // 对应98.74 + FLG_STAGE02_RADIO_BROADCAST_FIRST
    Second  // 对应21.25 + FLG_STAGE02_RADIO_BROADCAST_SECOND
}

public class RadioUI : MonoBehaviour
{
    [Header("旋钮控制")]
    public KnobController integerKnob;    // 整数部分旋钮
    public KnobController decimalKnob;    // 小数部分旋钮

    [Header("频率显示")]
    public TextMeshProUGUI frequencyDisplay;

    [Header("频率范围")]
    public int minInteger = 0;
    public int maxInteger = 100;
    public int minDecimal = 0;
    public int maxDecimal = 99;
    public float targetFreqTolerance = 0.00f; // 目标频率容差（允许微小误差）

    [Header("电台设置")]
    public List<RadioStation> stations = new List<RadioStation>();
    public Button quitButton;
    // 当前频率
    private int currentInteger = 50;
    private int currentDecimal = 50;

    private FlagService flagService;

    // 计时状态管理（避免重复启动协程）
    private bool isTimingForFirst = false; // 对应98.74频率
    private bool isTimingForSecond = false; // 对应21.25频率
    // 协程引用（用于中途终止计时）
    private Coroutine timingCoroutineFirst;
    private Coroutine timingCoroutineSecond;
    // 目标频率与Flag映射
    private readonly (float targetFreq, string flagName) targetFirst = (98.74f, "FLG_STAGE02_RADIO_BROADCAST_FIRST");
    private readonly (float targetFreq, string flagName) targetSecond = (21.25f, "FLG_STAGE02_RADIO_BROADCAST_SECOND");
    private bool isRightFrequence = true;

    void Start()
    {
        WwiseManager.StopSFX();
        flagService = GameContext.Instance.FlagService;
        // 设置旋钮回调
        if (integerKnob != null)
        {
            integerKnob.onValueChanged.AddListener(OnIntegerKnobChanged);
            integerKnob.SetRange(minInteger, maxInteger);
        }

        if (decimalKnob != null)
        {
            decimalKnob.onValueChanged.AddListener(OnDecimalKnobChanged);
            decimalKnob.SetRange(minDecimal, maxDecimal);
        }

        UpdateFrequencyDisplay();
        quitButton.onClick.AddListener(OnQuitButtonClicked);
    }
    void Update()
    {
        CheckStationProximity();
        CheckTargetFrequencies();
    }

    void OnQuitButtonClicked()
    {
        RecoverState();
        gameObject.SetActive(false);
        WwiseManager.StopSFX();
        WwiseManager.Play(WwiseEvents.ButtonClick);
        if (GameStateManager.Instance.GetCurrentGameState() != 2) return;

        if (flagService.IsReached("FLG_STAGE02_RADIO_BROADCAST_SECOND")
            && flagService.IsReached("FLG_STAGE02_STUDY_PHOTO_REVIEW")
            && flagService.IsReached("FLG_STAGE02_AO_RECORD_RETRIEVED"))
        {
            GameStateManager.Instance.SetCurrentGameState(3);
            flagService.Reach("FLG_STAGE02_REQUIRED_SET_COMPLETE");
            SceneController.instance.LoadSceneWithLoading("SpecialTalkingScene");
        }
    }

    // 整数旋钮变化回调
    void OnIntegerKnobChanged(int value)
    {
        currentInteger = value;
        UpdateFrequencyDisplay();
    }

    // 小数旋钮变化回调
    void OnDecimalKnobChanged(int value)
    {
        currentDecimal = value;
        UpdateFrequencyDisplay();
    }

    // 获取当前完整频率
    public float GetCurrentFrequency()
    {
        return currentInteger + (currentDecimal / 100f);
    }

    void UpdateFrequencyDisplay()
    {
        if (frequencyDisplay != null)
        {
            frequencyDisplay.text = $"{currentInteger:D2}.{currentDecimal:D2} FM";
        }
    }

    void CheckStationProximity()
    {
        if (isRightFrequence && !(Mathf.Abs(GetCurrentFrequency() - targetFirst.targetFreq) <= targetFreqTolerance)
            && !(Math.Abs(GetCurrentFrequency() - targetSecond.targetFreq) <= targetFreqTolerance))
        {
            isRightFrequence = false;
            WwiseManager.PlaySfxOnly(WwiseEvents.Radio);
        }
    }

    private void RecoverState()
    {
        currentInteger = 50;
        currentDecimal = 50;
        UpdateFrequencyDisplay();
        integerKnob.Recover();
        decimalKnob.Recover();
    }

    /// <summary>
    /// 检测当前频率是否达到目标值，管理计时协程（核心修正：无ref参数）
    /// </summary>
    private void CheckTargetFrequencies()
    {
        // 1. 检测第一个目标：98.74 + FLG_STAGE02_RADIO_BROADCAST_FIRST
        bool isFirstInRange = Mathf.Abs(GetCurrentFrequency() - targetFirst.targetFreq) <= targetFreqTolerance;
        if (isFirstInRange)
        {
            if (!isTimingForFirst)
            {
                isTimingForFirst = true;
                // 启动协程时传入“First”标识，替代原ref参数
                timingCoroutineFirst = StartCoroutine(TimingForFlag(
                    targetFirst.targetFreq,
                    targetFirst.flagName,
                    TargetType.First,
                    WwiseEvents.BroadCast01
                ));
            }
        }
        else
        {
            if (isTimingForFirst && timingCoroutineFirst != null)
            {
                StopCoroutine(timingCoroutineFirst);
                timingCoroutineFirst = null;
                isTimingForFirst = false;
            }
        }

        // 2. 检测第二个目标：21.25 + FLG_STAGE02_RADIO_BROADCAST_SECOND
        bool isSecondInRange = Mathf.Abs(GetCurrentFrequency() - targetSecond.targetFreq) <= targetFreqTolerance;
        if (isSecondInRange && flagService.IsReached("FLG_STAGE02_ENTERED"))
        {
            if (!isTimingForSecond)
            {
                isTimingForSecond = true;
                // 启动协程时传入“Second”标识，替代原ref参数
                timingCoroutineSecond = StartCoroutine(TimingForFlag(
                    targetSecond.targetFreq,
                    targetSecond.flagName,
                    TargetType.Second,
                    WwiseEvents.BroadCast02
                ));
            }
        }
        else
        {
            if (isSecondInRange && timingCoroutineSecond != null)
            {
                StopCoroutine(timingCoroutineSecond);
                timingCoroutineSecond = null;
                isTimingForSecond = false;
            }
        }
    }

    /// <summary>
    /// 修正核心：用TargetType标识替代ref参数，直接修改对应状态
    /// </summary>
    private IEnumerator TimingForFlag(float targetFreq, string flagName, TargetType targetType, AK.Wwise.Event wwiseEvent)
    {
        yield return new WaitForSeconds(2f);

        // 2秒后校验频率是否仍在范围内
        bool isStillInRange = Mathf.Abs(GetCurrentFrequency() - targetFreq) <= targetFreqTolerance;
        if (isStillInRange && flagService != null && !flagService.IsReached(flagName))
        {
            flagService.Reach(flagName);
            WwiseManager.PlaySfxOnly(wwiseEvent);
            isRightFrequence = true;
            Debug.Log($"触发Flag：{flagName}（频率 {targetFreq} 保持2秒）");
        }

        // 根据TargetType标识，重置对应的计时状态（替代原ref参数的作用）
        switch (targetType)
        {
            case TargetType.First:
                isTimingForFirst = false;
                break;
            case TargetType.Second:
                isTimingForSecond = false;
                break;
        }
    }

    // 设置特定频率
    public void SetFrequency(int integerPart, int decimalPart)
    {
        currentInteger = Mathf.Clamp(integerPart, minInteger, maxInteger);
        currentDecimal = Mathf.Clamp(decimalPart, minDecimal, maxDecimal);

        if (integerKnob != null)
            integerKnob.SetValue(currentInteger);
        if (decimalKnob != null)
            decimalKnob.SetValue(currentDecimal);

        UpdateFrequencyDisplay();
    }
}