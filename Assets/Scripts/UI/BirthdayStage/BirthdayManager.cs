using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class BirthdayManager : MonoBehaviour
{
    [SerializeField] private Image Moao_Bubble;
    [SerializeField] private Image Qi_Bubble;
    [SerializeField] private Image Li_Bubble;
    [SerializeField] private Image Moao;
    [SerializeField] private Image Qi;
    [SerializeField] private Image Li;
    [SerializeField] private Image Black;
    [SerializeField] private Sprite Moao_Normal;
    [SerializeField] private Sprite Moao_Talking;
    [SerializeField] private Sprite Qi_Normal;
    [SerializeField] private Sprite Qi_Talking;
    [SerializeField] private Sprite Li_Normal;
    [SerializeField] private Sprite Li_Talking;
    [SerializeField] private GameObject WiseButtonUI;
    [SerializeField] private GameObject BlowButtonUI;
    [SerializeField] private Button WishButton;
    [SerializeField] private Button BlowButton;
    [SerializeField] private float BubbleAppearDuration = 1f;
    [SerializeField] private float BubbleCooldownDuration = 0.4f;
    [SerializeField] private float WishButtonAppearDuration;
    [SerializeField] private float WishButtonDisappearDuration;
    [SerializeField] private float BlackAppearDuartion = 1f;
    [SerializeField] private float BlackDisappearDuartion = 1f;
    [SerializeField] private float BlackEndAppearDuartion = 1.5f;
    [SerializeField] private float BlowCooldownDuration = 1f;
    private FlagService flagService;
    private void Awake()
    {
        flagService = GameContext.Instance.FlagService;
        WishButton?.onClick.AddListener(OnWishButtonClickCallBack);
        BlowButton?.onClick.AddListener(OnBlowButtonClickCallBack);
    }
    private void Start()
    {
        WiseButtonUI.SetActive(false);
        BlowButtonUI.SetActive(false);
        Black.gameObject.SetActive(false);
        Moao_Bubble.gameObject.SetActive(false);
        Li_Bubble.gameObject.SetActive(false);
        Qi_Bubble.gameObject.SetActive(false);
        StartCoroutine(SceneStart());
    }
    private void OnWishButtonClickCallBack()
    {
        StartCoroutine(OnWishButtonClick());
    }
    private IEnumerator OnWishButtonClick()
    {
        float elt = 0f;
        WishButton.interactable = false;
        DOTweenUIUtility.UI_FadeIn(Black.gameObject, BlackAppearDuartion);
        while (elt < BlackAppearDuartion)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        //TODO:播放对话 对话结束回调：AfterBlack 删掉下面的AfterBlack
        AfterBlack();
        // GameContext.Instance.DiaLogManager.StartDialog();
        
        elt = 0f;
        while (elt < BlowCooldownDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        
    }
    private void OnBlowButtonClickCallBack()
    {
        StartCoroutine(OnBlowButtonClick());
    }
    private IEnumerator OnBlowButtonClick()
    {
        float elt = 0f;
        DOTweenUIUtility.UI_FadeIn(Black.gameObject, BlackEndAppearDuartion);
        while (elt < BlackEndAppearDuartion)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        elt = 0f;
        while (elt < BlowCooldownDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        
        //TODO:播放吹蜡烛音效
        

        elt = 0f;
        while (elt < BlowCooldownDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        flagService.Reach("FLG_STAGE04_COMPLETED");
        //TODO:下面这个暂时先不解除注释 最后测试再解除
        // PlayerPrefs.SetInt("FLG_GAME_FINISHED", 1);
        SceneController.instance.LoadSceneDirect("Menu");
        Debug.Log("游戏通关");
        
    }
    private void AfterBlack()
    {
        BlowButtonUI.SetActive(true);
        WiseButtonUI.SetActive(false);
        DOTweenUIUtility.UI_FadeOut(Black.gameObject, BlackDisappearDuartion);

    }
    private IEnumerator SceneStart()
    {
        float elt = 0f;
        while (elt < BubbleCooldownDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        elt = 0f;
        DOTweenUIUtility.UI_FadeIn(Moao_Bubble.gameObject, BubbleAppearDuration);
        Moao.sprite = Moao_Talking;
        while (elt < BubbleAppearDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }

        elt = 0f;
        while (elt < BubbleCooldownDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        DOTweenUIUtility.UI_FadeIn(Li_Bubble.gameObject, BubbleAppearDuration);
        Li.sprite = Li_Talking;
        elt = 0f;
        while (elt < BubbleAppearDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }

        elt = 0f;
        while (elt < BubbleCooldownDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        DOTweenUIUtility.UI_FadeIn(Qi_Bubble.gameObject, BubbleAppearDuration);
        Qi.sprite = Qi_Talking;
        elt = 0f;
        while (elt < BubbleAppearDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        DOTweenUIUtility.UI_FadeIn(WiseButtonUI, WishButtonAppearDuration);
    }
}