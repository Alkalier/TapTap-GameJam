using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpecialTalkingScene : MonoBehaviour
{
    [SerializeField] private List<GameObject> panels;
    [SerializeField] private GameObject blackPanel;
    private bool isRandomPanel = true;
    private int currentPanel;
    private FlagService flagService;
    void Awake()
    {
        flagService = GameContext.Instance.FlagService;
        GameContext.Instance.apUI.gameObject.SetActive(false);
        GameContext.Instance.packageIcon.SetActive(false);
        TaskManager.Instance.taskUI.gameObject.SetActive(false);
        foreach (var panel in panels)
        {
            panel.SetActive(false);
        }
        blackPanel.SetActive(false);
        if (isRandomPanel)
        {
            int randomInt = Random.Range(0, panels.Count);
            panels[randomInt].SetActive(true);
            currentPanel = randomInt;
        }
        else blackPanel.SetActive(true);
    }

    void Start()
    {
        StartCoroutine(StartScene());
    }
    private IEnumerator StartScene()
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.SignMan);
        float elt = 0;
        while (elt < 1f)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        GameContext.Instance.DiaLogManager.StartDialog(78, SetPanel, LoadStage_3, true);
        WwiseManager.PlaySfxOnly(WwiseEvents.Footsteps_Long);
        
    }
    //在这个场景内 每次点击对话框的NEXT时，都进行一次调用
    public void SetPanel()
    {
        if (SceneManager.GetActiveScene().name != "SpecialTalkingScene") return;
        if (GameContext.Instance.DiaLogManager.GetCurrentDialogIndex() == 95) isRandomPanel = false;
        panels[currentPanel].SetActive(false);
        if (isRandomPanel)
        {
            int randomInt = Random.Range(0, panels.Count);
            panels[randomInt].SetActive(true);
            currentPanel = randomInt;
            return;
        }
        DOTweenUIUtility.UI_FadeIn(blackPanel, 1.5f);
    }
    public void LoadStage_3()
    {
        blackPanel.SetActive(true);
        SceneController.instance.LoadSceneWithLoading("Stage3");
        flagService.Reach("FLG_STAGE02_COMPLETED");
        WwiseManager.ChangeBGM(WwiseEvents.Music_Warm,4);
    }
}