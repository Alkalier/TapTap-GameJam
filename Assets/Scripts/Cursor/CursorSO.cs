using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "New Cursor", menuName = "UI/New Cursor")]
public class CursorSO : ScriptableObject
{
    [Header("光标基础设置")]
    public CursorType cursorType; // 关联的光标类型
    public Texture2D cursorTexture; // 光标纹理
    public Vector2 hotSpot = Vector2.zero; // 点击热点（光标生效位置）
    public CursorMode cursorMode = CursorMode.Auto; // 渲染模式（硬件/软件）

    // 验证SO配置的有效性
    private void OnValidate()
    {
        if (cursorTexture == null)
        {
            Debug.LogWarning($"{name}（{cursorType}）未设置光标纹理！", this);
        }
    }
}