using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoadUI : MonoBehaviour
{
    public static SaveLoadUI Instance;
    void Awake()
    {
        if (Instance)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
            SaveLoadService.Initialize(saveConfig);
        }
    }

    public Transform saveButtonGroup;
    public SaveButton saveButton;
    public SaveConfig saveConfig;

    public void UpdateUI()
    {
        for (int i = 0; i < saveButtonGroup.childCount; i++)
        {
            Destroy(saveButtonGroup.GetChild(i).gameObject);
        }
        int AutoSaveNum = SaveLoadService.GetMaxAutoSaveCount();
        for (int i = 0; i < AutoSaveNum; ++i)
        {
            SaveData saveInfo = SaveLoadService.GetAutoSaveInfo(i);
            if (saveInfo.saveId == null) continue;
            else
            {
                int currentIndex = i;
                GameObject button = Instantiate(saveButton.gameObject, saveButtonGroup);
                //绑定按钮事件
                SaveButton m_saveButton = button.GetComponent<SaveButton>();
                m_saveButton.saveId.text = (i + 1).ToString();
                m_saveButton.reason.text = saveInfo.triggerReason;
                m_saveButton.load.onClick.AddListener(delegate
                {
                    SaveLoadService.LoadAutoSave(currentIndex);
                    SceneController.instance.LoadSceneWithLoading("All Scene");
                    gameObject.SetActive(false);
                });
                m_saveButton.deleteSave.onClick.AddListener(delegate
                {
                    SaveLoadService.DeleteAutoSave(currentIndex);
                    UpdateUI();
                });
            }
        }
    }

    public void OnBackgroundClick()
    {
        gameObject.SetActive(false);
    }

    public void ShowSaveUI()
    {
        gameObject.SetActive(true);
        UpdateUI();
    }
}

