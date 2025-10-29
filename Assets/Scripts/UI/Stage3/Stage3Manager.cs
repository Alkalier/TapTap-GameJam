using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Stage3Manager : MonoBehaviour
{
    [SerializeField] private Image cheersButtonUI;
    [SerializeField] private Button cheersButton;
    [SerializeField] private Image progressBar; // 引用进度条Image组件
    [SerializeField] private Image progressBarBg;
    [SerializeField] private float progressDuration = 3f; // 进度条持续时间（秒）
    [SerializeField] private float waitingDuration = 1.5f;
    [SerializeField] private float desireDuration = 2f;
    [SerializeField] private GameObject photoUI;
    [SerializeField] private Button photoButton;
    [SerializeField] private float photoUIAppearDuration = 1f;
    [SerializeField] private float photoFadeInDuration = 0.2f;
    [SerializeField] private Image photoWhiteImage;
    [SerializeField] private Image memoryImage;
    [SerializeField] private Image cheersImage;
    private FlagService flagService;
    private PackageService packageService;
    private void Start()
    {
        GameContext.Instance.apUI.gameObject.SetActive(false);
        GameContext.Instance.packageIcon.SetActive(false);
        TaskManager.Instance.taskUI.gameObject.SetActive(false);
        cheersButtonUI.gameObject.SetActive(false);
        photoWhiteImage.gameObject.SetActive(false);
        memoryImage.gameObject.SetActive(true);
        cheersImage.gameObject.SetActive(true);
        photoUI.SetActive(false);
        flagService = GameContext.Instance.FlagService;
        if (!flagService.IsReached("FLG_STAGE03_ENTERED"))
            flagService.Reach("FLG_STAGE03_ENTERED");
        if (progressBar != null)
        {
            progressBar.fillAmount = 1f;
        }

        GameContext.Instance.DiaLogManager.DisplayText("大家", "好久不见！", EnterCheers);
        photoButton?.onClick.AddListener(OnPhotoButtonDown);
        packageService = GameContext.Instance.PackageService;
    }

    private void EnterCheers()
    {
        cheersButtonUI.gameObject.SetActive(true);
        progressBar.fillAmount = 1f;
        WwiseManager.PlaySfxOnly(WwiseEvents.People);
        StartCoroutine(UpdateProgressBar());
    }

    public IEnumerator EnterPhoto()
    {
        float elt = 0;
        while(elt < 2f)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        if (flagService.IsReached("FLG_STAGE03_ALL_DIALOGUES_DONE"))
        {
            GameContext.Instance.DiaLogManager.StartDialog(150, PhotoAppear, true);
        }
    }
    private void PhotoAppear()
    {
        DOTweenUIUtility.UI_FadeIn(photoUI, photoUIAppearDuration);
    }
    
    public void OnPhotoButtonDown()
    {
        DOTweenUIUtility.UI_FadeIn(photoWhiteImage.gameObject, photoFadeInDuration);
        DOTweenUIUtility.UI_FadeOut(memoryImage.gameObject, photoFadeInDuration);
        WwiseManager.PlaySfxOnly(WwiseEvents.Kacha);
        WwiseManager.ChangeBGM(WwiseEvents.Music_Broken, photoFadeInDuration * 3);
        flagService.Reach("FLG_STAGE03_COMPLETED");
        StartCoroutine(StageComplete());
    }   
    private IEnumerator StageComplete()
    {
        float elapsedTime = 0f;
        while (elapsedTime < photoFadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        packageService.ClearPackage();
        packageService.AddItem("ITEM_PHOTO_PARTY");
        //这里不需要异步场景加载
        GameStateManager.Instance.SetCurrentGameState(4);
        SceneController.instance.LoadSceneDirect("Monian's Room");
    }
    private IEnumerator UpdateProgressBar()
    {
        float elapsedTime = 0f;

        while (elapsedTime < progressDuration)
        {
            elapsedTime += Time.deltaTime;
            // 计算剩余进度（1 -> 0）
            float remainingProgress = 1 - (elapsedTime / progressDuration);
            progressBar.fillAmount = remainingProgress;
            yield return null; // 等待下一帧
        }
        elapsedTime = 0;
        while (elapsedTime < waitingDuration)
        {
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        WwiseManager.PlaySfxOnly(WwiseEvents.Glass);
        // 进度条走完，隐藏按钮
        DOTweenUIUtility.UI_FadeOut(cheersButtonUI.gameObject, desireDuration);
        DOTweenUIUtility.UI_FadeOut(cheersImage.gameObject, desireDuration);
    }
}