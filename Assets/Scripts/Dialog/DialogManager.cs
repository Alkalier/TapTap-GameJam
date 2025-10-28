using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System.Text.RegularExpressions;
using System;

public enum DiaLogType
{
    Item,
    NPC
}

public class DiaLogManager : MonoBehaviour
{
    public TextAsset dialogFile;

    /// <summary>
    /// 对话角色图像
    /// </summary>
    public Image image;

    /// <summary>
    /// 角色名字文本
    /// </summary>
    public TMP_Text nameText;

    /// <summary>
    /// 对话内容文本
    /// </summary>
    public TMP_Text dialogText;

    /// <summary>
    /// 角色图片列表
    /// </summary>
    public List<NPCImageGroup> NPCImages = new List<NPCImageGroup>();

    /// <summary>
    /// 角色名字对应图片的字典
    /// </summary>
    Dictionary<string, List<Sprite>> imageDic = new Dictionary<string, List<Sprite>>();

    /// <summary>
    /// 当前对话索引值
    /// </summary>
    private int dialogIndex;
    private int currentDialogIndex;

    /// <summary>
    /// 对话文本按行分割
    /// </summary>
    private string[] dialogRows;

    /// <summary>
    /// 继续按钮
    /// </summary>
    public GameObject dialogUI;

    /// <summary>
    /// 继续按钮
    /// </summary>
    public Button next;

    /// <summary>
    /// 选项按钮
    /// </summary>
    public GameObject optionButton;

    /// <summary>
    /// 选项按钮父节点
    /// </summary>
    public Transform buttonGroup;
    public TextEffectManager effectManager;
    [Header("文本显示设置")]
    [SerializeField] private float textSpeed = 0.05f; // 每个字符显示的时间间隔
    [SerializeField] private string corruptionChars = "!@#$%^&*()_+-=[]{}|;:,.<>?/~`";
    private float corruptionRate = 0.5f; // 50%的字符会被替换
    private bool isTyping = false; // 是否正在显示文本
    private Coroutine typingCoroutine; // 打字效果的协程引用
    public DiaLogType diaLogType;
    public Action onDialogEndCallback;
    public Action onNextCallBack;
    public float fadeInDuration = 1f;

    void Awake()
    {
        DontDestroyOnLoad(this);
        EventCenter.AddListener<int>(GameEvents.OnDialogueFinished, OnDialogueFinished);
        ReadText(dialogFile);
        foreach (var NPCImage in NPCImages)
        {
            imageDic.Add(NPCImage.name, NPCImage.image);
        }
    }
    
    // 获取当前显示对话文本的Index
    public int GetCurrentDialogIndex()
    {
        return currentDialogIndex;
    }

    //更新图片信息
    public void UpdateImage(string _name, string emotion = null)
    {
        int emotionIndex = 0;
        switch (emotion)
        {
            case "无表情":
                emotionIndex = 0;
                break;
            case "笑" :
                emotionIndex = 1;
                break;
            case "愤怒" :
                emotionIndex = 2;
                break;
            case "担心" :
                emotionIndex = 3;
                break;
        }
        if (imageDic.TryGetValue(_name, out List<Sprite> sprites))
        {
            image.sprite = sprites[emotionIndex];
        }
    }

    public void DisplayText(string _name, string _text, Action onDialogEnd = null, bool isFadeIn = false,
                                float _corruptionRate = 0f, float _textSpeed = 0.05f)
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.Text);
        onNextCallBack = null;
        image.gameObject.SetActive(false);
        next.gameObject.SetActive(true);
        nameText.gameObject.SetActive(true);
        corruptionRate = _corruptionRate;
        textSpeed = _textSpeed;
        diaLogType = DiaLogType.Item;
        onDialogEndCallback = onDialogEnd;
        if (isFadeIn)
        {
            DOTweenUIUtility.UI_FadeIn(dialogUI, fadeInDuration);
        }
        else
        {
            dialogUI.SetActive(true);
        }
        UpdateText(_name, _text);
    }

    public void StartDialog(int _id, Action onDialogEnd = null, bool isFadeIn = false)
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.Text);
        onNextCallBack = null;
        diaLogType = DiaLogType.NPC;
        dialogIndex = _id;
        // ReadText(_textAsset);
        onDialogEndCallback = onDialogEnd;
        nameText.gameObject.SetActive(true);
        if (isFadeIn)
        {
            DOTweenUIUtility.UI_FadeIn(dialogUI, 0.5f);
        }
        else
        {
            dialogUI.SetActive(true);
        }
        ShowDiaLogRow();
    }
    public void StartDialog(int _id, Action OnNext = null, Action onDialogEnd = null, bool isFadeIn = false)
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.Text);
        diaLogType = DiaLogType.NPC;
        dialogIndex = _id;
        // ReadText(_textAsset);
        onDialogEndCallback = onDialogEnd;
        onNextCallBack = OnNext;
        nameText.gameObject.SetActive(true);
        if (isFadeIn)
        {
            DOTweenUIUtility.UI_FadeIn(dialogUI, 0.5f);
        }
        else
        {
            dialogUI.SetActive(true);
        }
        ShowDiaLogRow();
    }
    public void ReadText(TextAsset _textAsset)
    {
        dialogRows = _textAsset.text.Split('\n').Skip(1).ToArray();//以换行来分割
        Debug.Log("读取成功");
    }

    public void SetDialogTextId(int _val) => dialogIndex = _val;
    public void SetTextSpeed(string _val) => textSpeed = float.Parse(_val);
    public void SetCorruptionRate(string _val) => corruptionRate = float.Parse(_val);

    #region 物品文本显示
    public void DisplayItemText(string _text, Action onDialogEnd = null, bool isFadeIn = false,
                                float _corruptionRate = 0f, float _textSpeed = 0.05f)
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.Text);
        onNextCallBack = null;
        onDialogEndCallback = null;
        image.gameObject.SetActive(false);
        next.gameObject.SetActive(true);
        nameText.gameObject.SetActive(false);
        corruptionRate = _corruptionRate;
        textSpeed = _textSpeed;
        diaLogType = DiaLogType.Item;
        onDialogEndCallback = onDialogEnd;
        if (isFadeIn)
        {
            DOTweenUIUtility.UI_FadeIn(dialogUI, fadeInDuration);
        }
        else
        {
            dialogUI.SetActive(true);
        }
        UpdateText("", _text);
    }
    #endregion

    #region 正常对话
    //更新文本信息
    private void UpdateText(string _name, string _text)
    {
        nameText.text = _name;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        effectManager.ClearAllEffects();
        dialogText.text = RemoveEffectTags(_text);
        dialogText.maxVisibleCharacters = int.MaxValue; // 显示所有字符
        if (corruptionRate > 0) ApplyCorruptionWithTMP();

        ParseEffectTags(_text);
        dialogText.maxVisibleCharacters = 0;
        // 开始新的打字效果
        typingCoroutine = StartCoroutine(TypeText());
    }

    private IEnumerator TypeText()
    {
        yield return null;
        isTyping = true;
        int totalCharacters = dialogText.textInfo.characterCount;
        for (int i = 0; i <= totalCharacters; i++)
        {
            dialogText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(textSpeed);
        }

        isTyping = false;
    }

    private void ShowDiaLogRow()
    {
        string[] cells = dialogRows[dialogIndex].Split(',');
        currentDialogIndex = dialogIndex;
        if (cells[0] == "#" && int.Parse(cells[1]) == dialogIndex)
        {
            SetTextSpeed(cells[6]);
            SetCorruptionRate(cells[7]);
            UpdateText(cells[2], cells[4]);
            if (cells[3] != "无")
            {
                image.gameObject.SetActive(true);
                UpdateImage(cells[3], cells[8]);
            }
            else
            {
                image.gameObject.SetActive(false);
            }
            dialogIndex = int.Parse(cells[5]);
            onNextCallBack?.Invoke();
            next.gameObject.SetActive(true);
        }
        else if (cells[0] == "&" && int.Parse(cells[1]) == dialogIndex)
        {
            next.gameObject.SetActive(false);//隐藏原来的按钮
            onNextCallBack?.Invoke();
            GenerateOption(dialogIndex);
        }
        else if (cells[0] == "END" && int.Parse(cells[1]) == dialogIndex)
        {
            dialogUI.SetActive(false);
            // EventCenter.Broadcast(GameEvents.OnDialogueFinished, GameDataManager.GetCurrentConsumeAp());
            // TODO:待完成最后跳转参数的输出
            onDialogEndCallback?.Invoke();
            Debug.Log("剧情结束");//这里结束
        }
        else Debug.LogError("未找到对应对话文本");
    }

    public void OnClickNext()
    {
        // 如果正在显示文本，立即完成显示
        if (isTyping)
        {
            CompleteTextDisplay();
        }
        else
        {
            switch (diaLogType)
            {
                case DiaLogType.Item:
                    dialogUI.SetActive(false);
                    onDialogEndCallback?.Invoke();
                    EventCenter.Broadcast(GameEvents.OnDialogueFinished, GameDataManager.GetCurrentConsumeAp());
                    break;
                case DiaLogType.NPC:
                    ShowDiaLogRow();
                    break;
            }
        }
    }

    public void CompleteTextDisplay()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        dialogText.maxVisibleCharacters = dialogText.textInfo.characterCount;
        isTyping = false;
    }

    public void OnDialogueFinished(int currentConsumeAp)
    {
        GameDataManager.DecreaseCurrentAp(currentConsumeAp);
    }

    #endregion

    #region 分支选项
    public void GenerateOption(int _index)//生成按钮
    {
        string[] cells = dialogRows[_index].Split(',');
        if (cells[0] == "&")
        {
            GameObject button = Instantiate(optionButton, buttonGroup);
            //绑定按钮事件
            button.GetComponentInChildren<TMP_Text>().text = cells[4];
            button.GetComponent<Button>().onClick.AddListener(delegate
            {
                OnOptionClick(int.Parse(cells[5]));
            }
            );
            GenerateOption(_index + 1);
        }
    }

    public void OnOptionClick(int _id)
    {
        WwiseManager.PlaySfxOnly(WwiseEvents.ButtonOn);
        dialogIndex = _id;
        ShowDiaLogRow();
        for (int i = 0; i < buttonGroup.childCount; i++)
        {
            Destroy(buttonGroup.GetChild(i).gameObject);
        }
    }
    #endregion

    #region 字符特效
    /// <summary>
    /// 移除所有特效标签，返回纯文本
    /// </summary>
    private string RemoveEffectTags(string text)
    {
        string result = text;

        // 移除特效标签 {effect:type:intensity:speed}文字{/effect}
        result = Regex.Replace(result, @"\{effect:[^}]+\}(.*?)\{\/effect\}", "$1");

        return result;
    }

    /// <summary>
    /// 解析特效标签并创建特效
    /// </summary>
    private void ParseEffectTags(string text)
    {
        // 匹配特效标签
        string pattern = @"(\{effect:[^}]+\})(.*?)(\{\/effect\})";
        MatchCollection matches = Regex.Matches(text, pattern);

        string displayText = RemoveEffectTags(text);
        int currentIndex = 0;

        foreach (Match match in matches)
        {
            string fullTag = match.Groups[1].Value;
            string content = match.Groups[2].Value;

            // 在显示文本中找到内容的起始和结束索引
            int startIndex = displayText.IndexOf(content, currentIndex);
            if (startIndex == -1) continue;

            int endIndex = startIndex + content.Length - 1;
            currentIndex = endIndex + 1;

            // 创建特效
            effectManager.ParseAndAddEffect(fullTag, content, startIndex, endIndex);
        }
    }
    #endregion

    #region 乱码效果
    public void ApplyCorruptionWithTMP()
    {
        // 获取当前文本
        string currentText = dialogText.text;

        // 强制TMP解析文本
        dialogText.ForceMeshUpdate();

        TMP_TextInfo textInfo = dialogText.textInfo;

        if (textInfo.characterCount == 0) return;

        // 使用StringBuilder提高性能
        System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder(currentText);
        System.Random random = new System.Random();

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            // 只处理可见字符（非空格、非标签字符）
            if (charInfo.isVisible && !char.IsWhiteSpace(charInfo.character))
            {
                if (random.NextDouble() < corruptionRate)
                {
                    // 使用index属性直接定位到字符位置
                    stringBuilder[charInfo.index] = corruptionChars[random.Next(corruptionChars.Length)];
                }
            }
        }

        // 应用修改后的文本
        dialogText.text = stringBuilder.ToString();
    }
    #endregion
}

[Serializable]
public class Dialog
{
    public string name;
    public string text;
}
[Serializable]
public class NPCImageGroup
{
    public string name;
    public List<Sprite> image = new List<Sprite>();
}