using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class KnobController : MonoBehaviour, IDragHandler, IBeginDragHandler, IPointerDownHandler
{
    [Header("旋钮设置")]
    public RectTransform knobTransform;
    public Image knobImage;
    public float rotationSensitivity = 4f;
    public float minRotation = -150f;
    public float maxRotation = 150f;
    
    [Header("数值范围")]
    public int minValue = 0;
    public int maxValue = 100;
    public int currentValue = 50;
    
    [Header("显示设置")]
    public Text valueDisplay;

    public UnityEvent<int> onValueChanged;
    
    private float currentRotation = 0f;
    private Vector2 previousDirection;
    private bool isDragging = false;

    void Start()
    {
        Initialize();
    }
    
    void Initialize()
    {
        UpdateRotationFromValue();
        UpdateValueDisplay();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnBeginDrag(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        previousDirection = (eventData.position - (Vector2)transform.position).normalized;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        Vector2 currentDirection = (eventData.position - (Vector2)transform.position).normalized;

        // 方法1：使用叉积计算旋转方向（更稳定）
        float rotationDelta = CalculateRotationDelta(previousDirection, currentDirection);

        // 应用旋转
        RotateKnob(rotationDelta);

        previousDirection = currentDirection;
    }
    
    public void Recover()
    {
        currentValue = 50;
        UpdateRotationFromValue();
    }

    // 方法1：使用叉积计算旋转角度（推荐）
    private float CalculateRotationDelta(Vector2 from, Vector2 to)
    {
        // 计算两个方向向量的叉积来确定旋转方向
        float cross = from.x * to.y - from.y * to.x;
        
        // 计算角度差（带方向）
        float angle = Vector2.SignedAngle(from, to);
        
        // 使用叉积的符号来确定旋转方向，避免角度跳跃问题
        float rotationDelta = angle;
        
        // 处理角度跳跃（当从-180°跳到180°时）
        if (Mathf.Abs(angle) > 180f)
        {
            rotationDelta = angle - Mathf.Sign(angle) * 360f;
        }
        
        return rotationDelta * rotationSensitivity;
    }

    // 方法2：简化的角度计算（备选方案）
    private float CalculateRotationDeltaSimple(Vector2 from, Vector2 to)
    {
        float fromAngle = Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg;
        float toAngle = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg;
        
        float delta = toAngle - fromAngle;
        
        // 处理角度跨越180度边界的情况
        if (delta > 180f) delta -= 360f;
        if (delta < -180f) delta += 360f;
        
        return delta * rotationSensitivity;
    }

    void RotateKnob(float rotationDelta)
    {
        currentRotation += rotationDelta;
        currentRotation = Mathf.Clamp(currentRotation, minRotation, maxRotation);
        
        knobTransform.rotation = Quaternion.Euler(0, 0, currentRotation);
        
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

    // 重置拖拽状态
    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
    }
}