using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class PasswordUI : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Transform packageItemGroup;
    public int passwordLength = 4;
    public string truePassword;
    private FlagService flagService;
    private StringBuilder currentPassword = new StringBuilder();
    [SerializeField] private GameObject musicbox;
    [SerializeField] private float MusicboxAppearDuration = 1f;
    [SerializeField] private float SceneChangeDuration = 3f;
    [SerializeField] private Image whiteImage;
    [SerializeField] private float whiteImageAppearDuration = 2f;
    void Awake()
    {
        Init();
        flagService = GameContext.Instance.FlagService;
    }

    private void Init()
    {
        if (GameContext.Instance.FlagService.IsReached("FLG_STAGE03_COMPLETED"))
        {
            int[] num = { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 };
            for (int i = 0; i < 10; i++)
            {
                int targetNum = num[i];
                packageItemGroup.GetChild(i).GetComponent<Button>().onClick.AddListener(delegate
                {
                    WwiseManager.PlaySfxOnly(WwiseEvents.Decode);
                    if (currentPassword.Length < passwordLength)
                    {
                        currentPassword.Append(targetNum.ToString());
                        text.text = currentPassword.ToString();
                    }
                }
                );
            }
        }
        else
        {
            for (int i = 0; i < 10; i++)
            {
                int currentIndex = i;
                packageItemGroup.GetChild(i).GetComponent<Button>().onClick.AddListener(delegate
                {
                    WwiseManager.PlaySfxOnly(WwiseEvents.Decode);
                    if (currentPassword.Length < passwordLength)
                    {
                        currentPassword.Append(((currentIndex + 1) % 10).ToString());
                        text.text = currentPassword.ToString();
                    }
                }
                );
            }
        }

        packageItemGroup.GetChild(10).GetComponent<Button>().onClick.AddListener(delegate
            {
                WwiseManager.PlaySfxOnly(WwiseEvents.Decode);
                if (currentPassword.Length - 1 < 0) return;
                currentPassword.Remove(currentPassword.Length - 1, 1);
                text.text = currentPassword.ToString();
            }
            );

        packageItemGroup.GetChild(11).GetComponent<Button>().onClick.AddListener(delegate
            {
                WwiseManager.PlaySfxOnly(WwiseEvents.Decode);
                if (text.text == truePassword)
                {
                    Debug.Log("密码正确！");
                    if (flagService.IsReached("FLG_STAGE04_ENTERED"))
                    {
                        DOTweenUIUtility.UI_FadeIn(musicbox, MusicboxAppearDuration);
                        DOTweenUIUtility.UI_FadeOut(this.gameObject, MusicboxAppearDuration, false);
                        WwiseManager.PlaySfxOnly(WwiseEvents.Decode);
                        StartCoroutine(PasswordEnter());
                        flagService.Reach("FLG_STAGE01_ATTIC_BOX_PICKED");
                    }
                }
                else
                {
                    Debug.Log("密码错误！");
                    //TODO:密码错误音效
                    text.text = ""; // 清空输入
                    currentPassword.Clear();
                }
            }
            );
    }
    
    public void OnBackgroundClick()
    {
        text.text = ""; // 清空输入
        currentPassword.Clear();
        WwiseManager.Play(WwiseEvents.ButtonClick);
        gameObject.SetActive(false);
    }

    private IEnumerator PasswordEnter()
    {
        float elt = 0f;
        WwiseManager.ChangeBGM(WwiseEvents.Music_MusicBox, MusicboxAppearDuration * 4);
        while (elt < MusicboxAppearDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        //TODO:如果有 展示八音盒描述文本 并把下一行删掉 ChangeSceneCallBack作为描述文本结束后的回调 如果没有 啥都不用干

        ChangeSceneCallBack();
    }
    private void ChangeSceneCallBack()
    {
        StartCoroutine(ChangeScene());
    }
    private IEnumerator ChangeScene()
    {
        float elt = 0f;
        while (elt < whiteImageAppearDuration)
        {
            elt += Time.deltaTime;
            yield return null;
        }
        SceneController.instance.LoadSceneWithLoading("Birthday");
        
    }
}
