using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[System.Serializable]
public class RadioStation
{
    public string stationName;
    public float frequency; // 目标频率
    public float tolerance = 0.4f; // 频率容差
}

public class RadioUI : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    [Header("UI Elements")]
    public RectTransform knobTransform; // 旋钮的RectTransform
    public TextMeshProUGUI frequencyDisplay; // 频率显示文本
    
    [Header("Tuning Settings")]
    public float minFrequency = 63.5f; // 最小频率
    public float maxFrequency = 108.0f; // 最大频率
    public float currentFrequency = 90.0f; // 当前频率
    public float rotationSensitivity = 3f; // 旋转灵敏度
    
    [Header("Radio Stations")]
    public List<RadioStation> stations = new List<RadioStation>();
    
    
    private float currentRotation = 0f;
    private float previousRotation = 0f;
    
    void Start()
    {
        // 初始化音频源
        UpdateFrequencyDisplay();
    }
    
    void Update()
    {
        CheckStationProximity();
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        // 记录开始拖拽时的旋转角度
        Vector2 direction = eventData.position - (Vector2)knobTransform.position;
        previousRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        // 计算旋转角度变化
        Vector2 direction = eventData.position - (Vector2)knobTransform.position;
        float newRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        float rotationDelta = newRotation - previousRotation;
        
        // 处理旋转超过180度的情况
        if (rotationDelta > 180f) rotationDelta -= 360f;
        if (rotationDelta < -180f) rotationDelta += 360f;
        
        // 更新旋钮旋转和频率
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
        // 根据旋转角度变化更新频率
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
        foreach (var station in stations)
        {
            float frequencyDifference = Mathf.Abs(currentFrequency - station.frequency);

            if (frequencyDifference <= station.tolerance)
            {
                // 在有效范围内                
                // 根据距离调整音量（越接近频率中心音量越大）
                float volume = 1f - (frequencyDifference / station.tolerance);
                // TODO音频 设置杂音音量为 （1 - volume）
                // TODO音频 播放正确音频，音量为 （volume）

            }
            else
            {
                // 不在范围内
                // TODO音频 播放杂音
            }
        }
    }
    
    public void CloseRadioUI()
    {
        gameObject.SetActive(false);
    }
    
    // 公共方法用于测试
    public void SetFrequency(float frequency)
    {
        currentFrequency = Mathf.Clamp(frequency, minFrequency, maxFrequency);
        UpdateFrequencyDisplay();
    }
    
    public float GetCurrentFrequency()
    {
        return currentFrequency;
    }
}