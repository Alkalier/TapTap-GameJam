//事件列表
public enum GameEvents
{
    OnFlagChanged,
    OnActionPointChanged,
    OnDialogueFinished,
    OnVolumeChanged,
    OnBGMVolumeChanged,
    OnEffectVolumeChanged
}

public delegate void CallBack();
public delegate void CallBack<T1>(T1 arg1);
public delegate void CallBack<T1, T2>(T1 arg1, T2 arg2);