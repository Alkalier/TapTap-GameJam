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

    public void UpdateEffect() => EventCenter.Broadcast(GameEvents.OnEffectVolumeChanged, effectSlider.value);
    public void UpdateVolume() => EventCenter.Broadcast(GameEvents.OnVolumeChanged, volumeSlider.value);
    public void UpdateBGM() => EventCenter.Broadcast(GameEvents.OnEffectVolumeChanged, bgmSlider.value);
    public void Close() => gameObject.SetActive(false);
}
