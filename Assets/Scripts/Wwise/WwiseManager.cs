using System;
using UnityEngine;
using AK.Wwise;
using Event = AK.Wwise.Event;
using System.Collections;
// 补充协程运行器（用于在静态类中处理协程）
internal class CoroutineRunner : MonoBehaviour { }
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
    private static CoroutineRunner _coroutineRunner = new CoroutineRunner();
    private static Coroutine _currentFadeCoroutine; // 用于中断正在进行的过渡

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
        InitCoroutineRunner();

        _isInitialized = true;
        EventCenter.AddListener(GameEvents.OnActionPointChanged,OnScoreDownVoice);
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
    private static void OnScoreDownVoice()
    {
        if (GameStateManager.Instance.GetCurrentGameState() != 1) return;
            WwiseManager.Play(WwiseEvents.Score_down);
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
    public static void PlaySfxOnly(Event audioEvent)
    {
        StopSFX();
        Play(audioEvent);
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
        foreach (var Event in WwiseEvents.allEvents)
        {
            Event.Stop(_defaultAudioEmitter);
        }
    }
    public static void StopBGM()
    {
        foreach (var Event in WwiseEvents.allMusic)
        {
            Event.Stop(_defaultAudioEmitter);
        }
    }
    public static void StopSFX()
    {
        foreach (var Event in WwiseEvents.allSFX)
        {
            Event.Stop(_defaultAudioEmitter);
        }
    }
    
    #endregion
   #region 新增：切换BGM方法
    /// <summary>
    /// 平滑切换BGM
    /// </summary>
    /// <param name="targetBgm">目标BGM事件</param>
    /// <param name="changeTime">过渡总时间（音量降低和恢复各占一半）</param>
    public static void ChangeBGM(Event targetBgm, float changeTime)
    {
        // 1. 检查WwiseManager是否初始化
        if (!_isInitialized)
        {
            Debug.LogError("调用ChangeBGM前，请先执行WwiseManager.Init()！");
            return;
        }

        // 2. 检查协程运行器是否存在（防止Init中创建失败的极端情况）
        if (_coroutineRunner == null)
        {
            Debug.LogError("Wwise协程运行器未创建，尝试重新初始化...");
            InitCoroutineRunner(); // 重新尝试创建
            if (_coroutineRunner == null)
            {
                Debug.LogError("协程运行器创建失败，无法执行平滑切换BGM");
                return;
            }
        }

        // 3. 检查目标BGM事件是否为空
        if (targetBgm == null)
        {
            Debug.LogError("目标BGM事件（targetBgm）不能为空！");
            return;
        }

        // 5. 处理过渡时间为0的情况（硬切换）
        if (changeTime <= 0)
        {
            ForceChangeBGM(targetBgm);
            return;
        }

        // 6. 中断正在进行的过渡，启动新过渡
        if (_currentFadeCoroutine != null)
        {
            _coroutineRunner.StopCoroutine(_currentFadeCoroutine);
        }
        _currentFadeCoroutine = _coroutineRunner.StartCoroutine(SmoothBgmTransition(targetBgm, changeTime));
    }
    // 初始化协程运行器（用于处理平滑过渡的协程）
    private static void InitCoroutineRunner()
    {
        // 1. 避免重复创建：如果已经有运行器，就不再新建
        if (_coroutineRunner == null)
        {
            // 2. 创建一个隐藏的 GameObject，作为协程运行器的载体
            var runnerObj = new GameObject("WwiseCoroutineRunner");
            // 3. 给这个 GameObject 添加 CoroutineRunner 组件（内部空的 MonoBehaviour）
            _coroutineRunner = runnerObj.AddComponent<CoroutineRunner>();
            // 4. 设为跨场景保留，避免场景切换后协程中断
            GameObject.DontDestroyOnLoad(runnerObj);
        }
    }
    /// <summary>
    /// 硬切换BGM（无过渡效果）
    /// </summary>
    private static void ForceChangeBGM(Event targetBgm)
    {
        var originalVolume = GameDataManager.musicVolume;
        // 直接设置音量为0
        SetVolume(WwiseSoundSwitch.MusicVolume, 0);
        // 停止所有BGM
        StopBGM();
        // 播放新BGM
        Play(targetBgm);
        // 恢复原始音量
        SetVolume(WwiseSoundSwitch.MusicVolume, originalVolume);
    }

    /// <summary>
    /// 平滑过渡BGM的协程
    /// </summary>
    private static IEnumerator SmoothBgmTransition(Event targetBgm, float changeTime)
    {
        var originalVolume = GameDataManager.musicVolume;
        var elapsedTime = 0f;

        // 第一阶段：平滑降低音量到0
        while (elapsedTime < changeTime)
        {
            var t = elapsedTime / changeTime;
            var currentVolume = Mathf.Lerp(originalVolume, 0, t);
            SetVolume(WwiseSoundSwitch.MusicVolume, currentVolume);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 确保音量已降到0
        SetVolume(WwiseSoundSwitch.MusicVolume, 0);

        // 停止所有正在播放的BGM
        StopBGM();

        // 播放新的BGM
        Play(targetBgm);

        // 第二阶段：平滑恢复音量到原始值
        elapsedTime = 0f;
        while (elapsedTime < changeTime)
        {
            var t = elapsedTime / changeTime;
            var currentVolume = Mathf.Lerp(0, originalVolume, t);
            SetVolume(WwiseSoundSwitch.MusicVolume, currentVolume);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 确保音量恢复到原始值
        SetVolume(WwiseSoundSwitch.MusicVolume, originalVolume);

        _currentFadeCoroutine = null;
        Debug.Log($"BGM切换完成：{targetBgm}");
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