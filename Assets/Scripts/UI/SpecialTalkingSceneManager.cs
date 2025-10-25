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
        GameContext.Instance.DiaLogManager.StartDialog(73, SetPanel, true);
    }

    public void Update()
    {
        Test();
    }
    private int clickTimes = 0;
    private void Test()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SetPanel();
            clickTimes++;
        }
        if (clickTimes == 10)
        {
            isRandomPanel = false;
        }
        if(clickTimes == 12)
        {
            flagService.Reach("FLG_STAGE02_COMPLETED");
            SceneController.instance.LoadSceneDirect("Stage3");
        }
    }

    //TODO:在这个场景内 每次点击对话框的NEXT时，都进行一次调用
    public void SetPanel()
    {
        if (SceneManager.GetActiveScene().name != "SpecialTalkingScene") return;

        panels[currentPanel].SetActive(false);

        if (isRandomPanel)
        {
            int randomInt = Random.Range(0, panels.Count);
            panels[randomInt].SetActive(true);
            currentPanel = randomInt;
            return;
        }

        blackPanel.SetActive(true);
        
    }
}