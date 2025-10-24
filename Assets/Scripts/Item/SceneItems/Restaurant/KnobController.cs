using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class KnobController : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    [Header("旋钮设置")]
    public RectTransform knobTransform;
    public Image knobImage;
    public float rotationSensitivity = 2f;
    public float minRotation = -150f;
    public float maxRotation = 150f;
    
    [Header("数值范围")]
    public int minValue = 0;
    public int maxValue = 100;
    public int currentValue = 50;
    
    [Header("显示设置")]
    public Text valueDisplay; // 可选：显示当前数值
    
    // 事件
    public UnityEvent<int> onValueChanged;
    
    private float currentRotation = 0f;
    private float previousRotation = 0f;
    private bool isInitialized = false;
    
    void Start()
    {
        Initialize();
    }
    
    void Initialize()
    {
        if (isInitialized) return;
        
        // 初始化旋钮位置
        UpdateRotationFromValue();
        UpdateValueDisplay();
        isInitialized = true;
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        Vector2 direction = eventData.position - (Vector2)transform.position;
        previousRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 direction = eventData.position - (Vector2)transform.position;
        float newRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        float rotationDelta = newRotation - previousRotation;
        
        // 处理旋转超过180度的情况
        if (rotationDelta > 180f) rotationDelta -= 360f;
        if (rotationDelta < -180f) rotationDelta += 360f;
        
        // 更新旋钮旋转
        RotateKnob(rotationDelta);
        
        previousRotation = newRotation;
    }
    
    void RotateKnob(float rotationDelta)
    {
        currentRotation += rotationDelta * rotationSensitivity;
        currentRotation = Mathf.Clamp(currentRotation, minRotation, maxRotation);
        
        knobTransform.rotation = Quaternion.Euler(0, 0, currentRotation);
        
        // 更新数值
        UpdateValueFromRotation();
    }
    
    void UpdateValueFromRotation()
    {
        float rotationRatio = (currentRotation - minRotation) / (maxRotation - minRotation);
        int newValue = Mathf.RoundToInt(Mathf.Lerp(minValue, maxValue, rotationRatio));
        
        if (newValue != currentValue)
        {
            currentValue = newValue;
            onValueChanged?.Invoke(currentValue);
            UpdateValueDisplay();
        }
    }
    
    void UpdateRotationFromValue()
    {
        float valueRatio = (float)(currentValue - minValue) / (maxValue - minValue);
        currentRotation = Mathf.Lerp(minRotation, maxRotation, valueRatio);
        
        knobTransform.rotation = Quaternion.Euler(0, 0, currentRotation);
    }
    
    void UpdateValueDisplay()
    {
        if (valueDisplay != null)
        {
            valueDisplay.text = currentValue.ToString();
        }
    }
    
    // 公共方法：设置数值范围
    public void SetRange(int newMinValue, int newMaxValue)
    {
        minValue = newMinValue;
        maxValue = newMaxValue;
        currentValue = Mathf.Clamp(currentValue, minValue, maxValue);
        UpdateRotationFromValue();
        UpdateValueDisplay();
    }
    
    // 公共方法：设置当前数值
    public void SetValue(int value)
    {
        currentValue = Mathf.Clamp(value, minValue, maxValue);
        UpdateRotationFromValue();
        UpdateValueDisplay();
        onValueChanged?.Invoke(currentValue);
    }
    
    // 公共方法：获取当前数值
    public int GetValue()
    {
        return currentValue;
    }
}