using System;
using UnityEngine;
using AK.Wwise;
using Event = AK.Wwise.Event;

public enum WwiseSoundSwitch
{
    TotalVolume,
    MusicVolume,
    SFXVolume,
}


public static class WwiseManager
{
    private static GameObject _defaultAudioEmitter;
    private static bool _isInitialized = false;

    public static void Init()
    {
        if (_isInitialized) return;

        // 步骤1：检查Wwise引擎是否已启动
        if (!AkUnitySoundEngine.IsInitialized())
        {
            Debug.LogError("Wwise音频引擎未初始化！请检查Wwise集成是否正确。");
            return;
        }

        // 步骤2：创建默认音频载体
        InitDefaultAudioEmitter();

        _isInitialized = true;
        Debug.Log("WwiseManager初始化完成");
    }

    // 初始化默认音频载体（复用之前的逻辑）
    private static void InitDefaultAudioEmitter()
    {
        _defaultAudioEmitter = GameObject.FindWithTag("AudioEmitter");
        if (_defaultAudioEmitter == null)
        {
            _defaultAudioEmitter = new GameObject("DefaultAudioEmitter");
            _defaultAudioEmitter.tag = "AudioEmitter";
            GameObject.DontDestroyOnLoad(_defaultAudioEmitter); // 跨场景保留
        }
    }



    #region 简化的音频调用接口
    /// <summary>
    /// 播放音频事件（使用默认载体，无需传GameObject）
    /// </summary>
    public static void Play(Event audioEvent)
    {
        Debug.Log($"播放音乐{audioEvent}");
        Play(audioEvent, _defaultAudioEmitter);
    }

    /// <summary>
    /// 播放音频事件（可指定载体）
    /// </summary>
    public static void Play(Event audioEvent, GameObject emitter)
    {
        if (audioEvent == null || emitter == null) return;
        
        BeforePost(audioEvent);
        audioEvent.Post(emitter);
        AfterPost(audioEvent);
    }

    /// <summary>
    /// 停止音频事件（使用默认载体）
    /// </summary>
    public static void Stop(Event audioEvent)
    {
        Stop(audioEvent, _defaultAudioEmitter);
    }

    /// <summary>
    /// 停止音频事件（可指定载体）
    /// </summary>
    public static void Stop(Event audioEvent, GameObject emitter)
    {
        if (audioEvent == null || emitter == null) return;

        BeforeStop(audioEvent);
        audioEvent.Stop(emitter);
        AfterStop(audioEvent);
    }
    public static void StopAll()
    {
        foreach(var Event in WwiseEvents.allEvent)
        {
            Event.Stop(_defaultAudioEmitter);
        }
    }
    #endregion

    #region 音量调节（简化参数）
    public static void SetVolume(WwiseSoundSwitch type, float volume)
    {
        string rtpcName = type switch
        {
            WwiseSoundSwitch.TotalVolume => WwiseConstants.RTPC_TotalVolume,
            WwiseSoundSwitch.MusicVolume => WwiseConstants.RTPC_MusicVolume,
            WwiseSoundSwitch.SFXVolume => WwiseConstants.RTPC_SFXVolume,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        AkUnitySoundEngine.SetRTPCValue(rtpcName, volume);
    }
    #endregion


    #region 事件回调（保持原逻辑）
    public static event Action<Event> OnBeforePost;
    public static event Action<Event> OnAfterPost;
    public static event Action<Event> OnBeforeStop;
    public static event Action<Event> OnAfterStop;

    private static void BeforePost(Event audioEvent)
    {
        OnBeforePost?.Invoke(audioEvent);
        Debug.Log($"[Wwise] 播放前: {audioEvent}");
    }

    private static void AfterPost(Event audioEvent)
    {
        OnAfterPost?.Invoke(audioEvent);
        Debug.Log($"[Wwise] 播放后: {audioEvent}");
    }

    private static void BeforeStop(Event audioEvent)
    {
        OnBeforeStop?.Invoke(audioEvent);
        Debug.Log($"[Wwise] 停止前: {audioEvent}");
    }

    private static void AfterStop(Event audioEvent)
    {
        OnAfterStop?.Invoke(audioEvent);
        Debug.Log($"[Wwise] 停止后: {audioEvent}");
    }
    #endregion
}