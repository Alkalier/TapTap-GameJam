using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;

[System.Serializable]
public class RadioStation
{
    public string stationName;
    public float frequency; // 目标频率
    public float tolerance = 0.4f; // 频率容差
}

// 新增：用于标识当前计时的目标频率（替代ref参数）
public enum TargetType
{
    First,  // 对应98.74 + FLG_STAGE02_RADIO_BROADCAST_FIRST
    Second  // 对应21.25 + FLG_STAGE02_RADIO_BROADCAST_SECOND
}

public class RadioUI : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    [Header("UI Elements")]
    public RectTransform knobTransform; // 旋钮的RectTransform
    public TextMeshProUGUI frequencyDisplay; // 频率显示文本
    
    [Header("Tuning Settings")]
    public float minFrequency = 0f; // 最小频率
    public float maxFrequency = 108.0f; // 最大频率
    public float currentFrequency = 90.0f; // 当前频率
    public float rotationSensitivity = 3f; // 旋转灵敏度
    public float targetFreqTolerance = 0.01f; // 目标频率容差（允许微小误差）
    
    [Header("Radio Stations")]
    public List<RadioStation> stations = new List<RadioStation>();
    
    
    private float currentRotation = 0f;
    private float previousRotation = 0f;
    private FlagService flagService;

    // 计时状态管理（避免重复启动协程）
    private bool isTimingForFirst = false; // 对应98.74频率
    private bool isTimingForSecond = false; // 对应21.25频率
    // 协程引用（用于中途终止计时）
    private Coroutine timingCoroutineFirst;
    private Coroutine timingCoroutineSecond;
    // 目标频率与Flag映射
    private readonly (float targetFreq, string flagName) targetFirst = (98.7f, "FLG_STAGE02_RADIO_BROADCAST_FIRST");
    private readonly (float targetFreq, string flagName) targetSecond = (21.2f, "FLG_STAGE02_RADIO_BROADCAST_SECOND");
    private bool isRightFrequence = true;
    
    void Start()
    {
        WwiseManager.StopAll();
        UpdateFrequencyDisplay();
        flagService = GameContext.Instance.FlagService;
    }
    
    void Update()
    {
        CheckStationProximity();
        CheckTargetFrequencies();
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        Vector2 direction = eventData.position - (Vector2)knobTransform.position;
        previousRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 direction = eventData.position - (Vector2)knobTransform.position;
        float newRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        float rotationDelta = newRotation - previousRotation;
        if (rotationDelta > 180f) rotationDelta -= 360f;
        if (rotationDelta < -180f) rotationDelta += 360f;
        
        RotateKnob(rotationDelta);
        UpdateFrequency(rotationDelta);
        previousRotation = newRotation;
    }
    
    void RotateKnob(float rotationDelta)
    {
        currentRotation += rotationDelta * rotationSensitivity;
        knobTransform.rotation = Quaternion.Euler(0, 0, currentRotation);
    }
    
    void UpdateFrequency(float rotationDelta)
    {
        float frequencyChange = rotationDelta * 0.5f;
        currentFrequency = Mathf.Clamp(currentFrequency + frequencyChange, minFrequency, maxFrequency);
        
        UpdateFrequencyDisplay();
    }
    
    void UpdateFrequencyDisplay()
    {
        if (frequencyDisplay != null)
        {
            frequencyDisplay.text = currentFrequency.ToString("F1") + " FM";
        }
    }

    void CheckStationProximity()
    {
        if(isRightFrequence && !(Mathf.Abs(currentFrequency - targetFirst.targetFreq) <= targetFreqTolerance)
            && !(Math.Abs(currentFrequency - targetSecond.targetFreq) <= targetFreqTolerance))
        {
            isRightFrequence = false;
            WwiseManager.StopAll();
            WwiseManager.Play(WwiseEvents.Radio);
        }
    }
    
    /// <summary>
    /// 检测当前频率是否达到目标值，管理计时协程（核心修正：无ref参数）
    /// </summary>
    private void CheckTargetFrequencies()
    {
        // 1. 检测第一个目标：98.74 + FLG_STAGE02_RADIO_BROADCAST_FIRST
        bool isFirstInRange = Mathf.Abs(currentFrequency - targetFirst.targetFreq) <= targetFreqTolerance;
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
        bool isSecondInRange = Mathf.Abs(currentFrequency - targetSecond.targetFreq) <= targetFreqTolerance;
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
        bool isStillInRange = Mathf.Abs(currentFrequency - targetFreq) <= targetFreqTolerance;
        if (isStillInRange && flagService != null && !flagService.IsReached(flagName))
        {
            flagService.Reach(flagName);
            WwiseManager.Play(wwiseEvent);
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
    
    public void CloseRadioUI()
    {
        gameObject.SetActive(false);
    }
    
    // 公共测试方法
    public void SetFrequency(float frequency)
    {
        currentFrequency = Mathf.Clamp(frequency, minFrequency, maxFrequency);
        UpdateFrequencyDisplay();
        CheckTargetFrequencies();
    }
    
    public float GetCurrentFrequency()
    {
        return currentFrequency;
    }
}