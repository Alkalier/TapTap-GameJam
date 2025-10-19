using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CursorService
{
    private Dictionary<CursorType, CursorSO> _cursorMap = new Dictionary<CursorType, CursorSO>();
    private CursorSO _defaultCursor;
    private CursorType _currentCursorType;

    #region Public Methods
    /// <summary>
    /// 初始化Cursor服务，仅GameContext调用
    /// </summary>
    /// <param name="allCursors"></param>
    /// <param name="defaultCursorType"></param>
    public void Initialize(List<CursorSO> allCursors, CursorType defaultCursorType = CursorType.Default)
    {
        _cursorMap.Clear();
        _defaultCursor = null;

        foreach (var cursor in allCursors)
        {
            if (cursor == null)
            {
                Debug.LogWarning($"{cursor.name}光标配置中包含空SO！");
                continue;
            }

            if (cursor.cursorTexture == null)
            {
                Debug.LogWarning($"{cursor.name}光标材质未配置！");
                continue;
            }

            if (_cursorMap.ContainsKey(cursor.cursorType))
            {
                Debug.LogWarning($"{cursor.name}光标重复，请检查！");
                continue;
            }

            _cursorMap.Add(cursor.cursorType, cursor);

            if (cursor.cursorType == defaultCursorType)
            {
                _defaultCursor = cursor;
            }
        }

        if (_defaultCursor == null)
        {
            Debug.LogError($"未找到默认光标类型{defaultCursorType}的配置！");
        }
        else
        {
            SetCursor(defaultCursorType);
        }
    }


    /// <summary>
    /// 设置光标样式
    /// </summary>
    /// <param name="cursorType"></param>
    public void SetCursor(CursorType cursorType)
    {
        if (_cursorMap.TryGetValue(cursorType, out var cursorSO))
        {
            ApplyCursor(cursorSO);
            _currentCursorType = cursorType;
        }
    }

    // 辅助接口：显示/隐藏光标
    public void SetVisible(bool visible)
    {
        Cursor.visible = visible;
    }

    // 辅助接口：锁定光标到屏幕
    public void Lock(bool isLocked)
    {
        Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
    }
    public CursorType GetCursorType()
    {
        return _currentCursorType;
    }
    #endregion

    private void ApplyCursor(CursorSO cursorSO)
    {
        Cursor.SetCursor(
            cursorSO.cursorTexture,
            cursorSO.hotSpot,
            cursorSO.cursorMode
        );
    }







}