using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SetUI : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider effectSlider;
    public Slider volumeSlider;

    public void UpdateEffect() => EventCenter.Broadcast(GameEvents.OnEffectVolumeChanged, effectSlider.value * 100);
    public void UpdateVolume() => EventCenter.Broadcast(GameEvents.OnVolumeChanged, volumeSlider.value * 100);
    public void UpdateBGM() => EventCenter.Broadcast(GameEvents.OnBGMVolumeChanged, bgmSlider.value * 100);
    public void Close()
    {
        WwiseManager.Play(WwiseEvents.ButtonClick);
        gameObject.SetActive(false);
    } 
    private void Start()
    {
        effectSlider.value = GameDataManager.sfxVolume / 100f;
        volumeSlider.value = GameDataManager.allVolume / 100f;
        bgmSlider.value = GameDataManager.musicVolume / 100f;
    }
}
