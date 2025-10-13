using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 音量类型，暂时写这几个，后续会进行调整
/// </summary>
public enum WwiseSoundSwitch
{
    TotalVolume,
    LevelVolume,
    SoundEffectVolume,
    MenuVolume
}

/// <summary>
/// 影响音乐播放的类型，这里暂时还没有，BPM是我自己编的
/// </summary>
public enum WwiseSwitchOption
{
    BPM
}
/// <summary>
/// 影响音乐播放类型下的具体属性，现在是我自己编的
/// </summary>
public enum WwiseBpmSwitch
{
    Slow,
    Normal,
    Fast
}
public static class WwiseManager
{
    public static event Action<AK.Wwise.Event> OnBeforePost;
    public static event Action<AK.Wwise.Event> OnAfterPost;
    public static event Action<AK.Wwise.Event> OnBeforeStop;
    public static event Action<AK.Wwise.Event> OnAfterStop;
    private static WwiseBpmSwitch _currentBpmSwitch;
#region Public Methods
    /// <summary>
    /// 调节音量的接口
    /// </summary>
    /// <param name="newSoundSwitch">需要调节的音量类型</param>
    /// <param name="currentVolume">需要调节到的音量大小</param>
    public static void ChangeSoundVolume(WwiseSoundSwitch newSoundSwitch, float currentVolume)
    {
        switch (newSoundSwitch)
        {
            case WwiseSoundSwitch.TotalVolume:
                AkUnitySoundEngine.SetRTPCValue("TotalVolume", currentVolume);
                break;
            case WwiseSoundSwitch.LevelVolume:
                AkUnitySoundEngine.SetRTPCValue("LevelVolume", currentVolume);
                break;
            case WwiseSoundSwitch.MenuVolume:
                AkUnitySoundEngine.SetRTPCValue("MenuVolume", currentVolume);
                break;
            case WwiseSoundSwitch.SoundEffectVolume:
                AkUnitySoundEngine.SetRTPCValue("SoundEffectVolume", currentVolume);
                break;
        }
    }
    /// <summary>
    /// 调用音频事件
    /// </summary>
    /// <param name="postEvent">音频事件 目前暂无 后续会在这个类里写成静态属性</param>
    /// <param name="go">一个承载了AkBank的实例</param>
    public static void Post(AK.Wwise.Event postEvent, GameObject go)
    {
        BeforePost(postEvent);

        postEvent.Post(go);

        AfterPost(postEvent);
    }
    /// <summary>
    /// 停止音频事件
    /// </summary>
    /// <param name="postEvent">音频事件 目前暂无 后续会在这个类里写成静态属性</param>
    /// <param name="go">一个承载了AkBank的实例</param>
    public static void Pause(AK.Wwise.Event postEvent, GameObject go)
    {
        BeforeStop(postEvent);

        postEvent.Stop(go);

        AfterStop(postEvent);
    }

    public static void ChangeSwitch(WwiseSwitchOption option, object switchParam, GameObject go)
    {
        switch (option)
        {
            case WwiseSwitchOption.BPM:
                if (!(switchParam is WwiseBpmSwitch))
                    throw new ArgumentException("[WwiseManager] Change Switch ERROR: Option can not corresponding the Switch Param");
                var bpm = (WwiseBpmSwitch)switchParam;
                ChangeBpmSwitch(bpm, go);
                break;
        }
    }
    #endregion

#region Private Methods
    private static void BeforePost(AK.Wwise.Event postEvent)
    {
        OnBeforePost?.Invoke(postEvent);
        Debug.Log($"[WwiseManager] Before Post: {postEvent}");
    }
    private static void AfterPost(AK.Wwise.Event postEvent)
    {
        OnAfterPost?.Invoke(postEvent);
        Debug.Log($"[WwiseManager] After Post: {postEvent}");
    }
    private static void BeforeStop(AK.Wwise.Event postEvent)
    {
        OnBeforeStop?.Invoke(postEvent);
        Debug.Log($"[WwiseManager] Before Stop: {postEvent}");
    }
    private static void AfterStop(AK.Wwise.Event postEvent)
    {
        OnAfterStop?.Invoke(postEvent);
        Debug.Log($"[WwiseManager] After Stop: {postEvent}");
    }


    private static void ChangeBpmSwitch(WwiseBpmSwitch newBpmSwitch, GameObject go)
    {
        _currentBpmSwitch = newBpmSwitch;
        switch (_currentBpmSwitch)
        {
            case WwiseBpmSwitch.Slow:
                AkUnitySoundEngine.SetSwitch("Bpm", "Slow", go);
                break;
            case WwiseBpmSwitch.Normal:
                AkUnitySoundEngine.SetSwitch("Bpm", "Normal", go);
                break;
            case WwiseBpmSwitch.Fast:
                AkUnitySoundEngine.SetSwitch("Bpm", "Fast", go);
                break;
        }
        Debug.Log($"[WwiseManager] Change Bpm Switch:{_currentBpmSwitch}");
    }
#endregion
}
