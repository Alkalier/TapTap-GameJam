using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class SpecialCameraManager : MonoBehaviour
{
    public static SpecialCameraManager instance { get; private set; }

    void Awake()
    {
        // 单例模式
        if (instance == null)
        {
            instance = this;
        }
        if (GameDataManager.GetSpecialCameraName() != null)
        {
            ChangeCamera(GameDataManager.GetSpecialCameraName());
        }
    }

    public List<SpecialCam> specialCameras = new List<SpecialCam>();
    public CinemachineVirtualCamera currentActiveCamera;
    public float BlurEffectDuration = 2f;

    public void ChangeCamera(string _roomName)
    {
        foreach (var specialCamera in specialCameras)
        {
            if (specialCamera.roomName == _roomName)
            {
                currentActiveCamera.Priority = 10;
                specialCamera.VirtualCamera.Priority = 20;
                currentActiveCamera = specialCamera.VirtualCamera;
                break;
            }
        }
    }

    public void ChangeCameraWithBlurEffect(string _roomName)
    {
        foreach (var specialCamera in specialCameras)
        {
            if (specialCamera.roomName == _roomName)
            {
                currentActiveCamera.Priority = 10;
                specialCamera.VirtualCamera.Priority = 20;
                currentActiveCamera = specialCamera.VirtualCamera;
                StartCoroutine(ApplyBlurEffect(BlurEffectDuration));
                break;
            }
        }
    }

    private IEnumerator ApplyBlurEffect(float _time)
    {
        float elapsed = 0f;
        DepthOfField depthOfField;
        Camera.main.GetComponent<PostProcessVolume>().profile.TryGetSettings(out depthOfField);
        float startBlurValue = depthOfField.focusDistance;
        while (elapsed < _time)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _time;
            float blurValue = -4f * (t - 0.5f) * (t - 0.5f) + 2f;
            depthOfField.focusDistance.value = startBlurValue / blurValue;
            yield return null;
        }
    }
}

[Serializable]
public class SpecialCam
{
    public string roomName;
    public CinemachineVirtualCamera VirtualCamera;
}
