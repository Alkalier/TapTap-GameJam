using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// 特效基类
public abstract class TextEffect
{
    public string effectName;
    public int startIndex;
    public int endIndex;
    public float intensity = 10000f;
    public float speed = 10f;
    
    public abstract Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time);
}

// 抖动特效
public class ShakeEffect : TextEffect
{
    public override Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time)
    {
        float seed = charIndex * 100 + vertexIndex;
        float x = Mathf.PerlinNoise(seed, time * speed) * 2 - 1;
        float y = Mathf.PerlinNoise(seed + 100, time * speed) * 2 - 1;
        return new Vector3(x, y, 0) * intensity * 0.5f;
    }
}

// 左右晃动特效
public class SwingEffect : TextEffect
{
    public override Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time)
    {
        // 根据字符位置产生相位差
        float phase = charIndex * 0.3f;
        float swing = Mathf.Sin(time * speed + phase) * intensity;
        return new Vector3(swing, 0, 0);
    }
}

// 上下弹动特效
public class BounceEffect : TextEffect
{
    public override Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time)
    {
        float phase = charIndex * 0.2f;
        // 使用绝对值让弹动更明显
        float bounce = Mathf.Abs(Mathf.Sin(time * speed + phase)) * intensity;
        return new Vector3(0, bounce, 0);
    }
}

// 波浪特效
public class WaveEffect : TextEffect
{
    public override Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time)
    {
        float wave = Mathf.Sin(time * speed + charIndex * 0.5f) * intensity;
        return new Vector3(0, wave, 0);
    }
}

// 旋转特效
public class RotateEffect : TextEffect
{
    public override Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time)
    {
        float angle = Mathf.Sin(time * speed + charIndex * 0.2f) * intensity * 10f;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        return rotation * (originalPosition - GetCenter(charIndex)) + GetCenter(charIndex) - originalPosition;
    }
    
    private Vector3 GetCenter(int charIndex)
    {
        // 返回字符中心点（简化实现）
        return Vector3.zero;
    }
}

// 脉冲缩放特效
public class PulseEffect : TextEffect
{
    public override Vector3 GetVertexOffset(int charIndex, int vertexIndex, Vector3 originalPosition, float time)
    {
        float scale = 1 + Mathf.Sin(time * speed) * intensity * 0.3f;
        Vector3 center = GetCenter(charIndex);
        return (originalPosition - center) * scale + center - originalPosition;
    }
    
    private Vector3 GetCenter(int charIndex)
    {
        return Vector3.zero;
    }
}