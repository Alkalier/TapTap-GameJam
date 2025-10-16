using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    [Header("行动点（AP）")]
    [SerializeField] private int currentAP = 10;// 当前行动点
    [SerializeField] private int maxAP = 10;// 最大行动点
    [SerializeField] private int baseInteractionAPCost = 1;// 基础互动消耗行动点
    [SerializeField] private int deepInteractionAPCost = 2;// 深入互动消耗行动点

    [Header("线索遗忘机制")]
    [SerializeField] private int apCostThresholdForClueForgotten = 5;// 线索遗忘的行动点消耗阙值

    [Header("家人关怀机制")]
    [SerializeField] private int apThresholdForFamilyCare = 3;// 触发家人关怀的行动值阈值
    [SerializeField] private int familyCareAPRecovery = 5;// 家人关怀恢复的行动值

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #region AP相关

    public int GetCurrentAP() => currentAP;

    public void SetCurrentAP(int value)
    {
        currentAP = Mathf.Clamp(value, 0, maxAP);
    }

    public int GetMaxAP() => maxAP;

    public void SetMaxAP(int value)
    {
        maxAP = Mathf.Max(value, currentAP);
    }

    public int GetBaseInteractionAPCost() => baseInteractionAPCost;

    public void SetBaseInteractionAPCost(int cost)
    {
        baseInteractionAPCost = Mathf.Max(1, cost);
    }

    public int GetDeepInteractionAPCost() => deepInteractionAPCost;

    public void SetDeepInteractionAPCost(int cost)
    {
        deepInteractionAPCost = Mathf.Max(1, cost);
    }

    #endregion

    #region 线索遗忘相关

    public int GetClueForgottenAPThreshold() => apCostThresholdForClueForgotten;

    public void SetClueForgottenAPThreshold(int threshold)
    {
        apCostThresholdForClueForgotten = Mathf.Max(1, threshold);
    }

    #endregion

    #region 家人关怀机制相关

    public int GetAPThresholdForFamilyCare() => apThresholdForFamilyCare;

    public void SetAPThresholdForFamilyCare(int threshold)
    {
        apThresholdForFamilyCare = Mathf.Max(1, threshold);
    }

    public int GetFamilyCareAPRecovery() => familyCareAPRecovery;

    public void SetFamilyCareAPRecovery(int recoveryValue)
    {
        familyCareAPRecovery = Mathf.Max(1, recoveryValue);
    }

    public void RecoverAPByFamilyCare()
    {
        int newAP = currentAP + familyCareAPRecovery;
        SetCurrentAP(newAP);
    }

    public bool IsFamilyCareTriggered()
    {
        return currentAP <= apThresholdForFamilyCare;
    }

    #endregion

    public bool ConsumeBaseAP()
    {
        if(currentAP >= baseInteractionAPCost)
        {
            SetCurrentAP(currentAP -  baseInteractionAPCost);
            return true;
        }
        return false;
    }

    public bool ConsumeDeepAP()
    {
        if (currentAP < deepInteractionAPCost)
        {
            SetCurrentAP(currentAP - deepInteractionAPCost);
            return true;
        }
        return false;
    }

}
