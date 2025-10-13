using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class DiaLogManager : MonoBehaviour
{
    /// <summary>
    /// 对话内容文本，csv格式
    /// </summary> 
    public TextAsset dialogDataFile;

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
    public List<Sprite> sprites = new List<Sprite>();

    /// <summary>
    /// 角色名字对应图片的字典
    /// </summary>
    Dictionary<string, Sprite> imageDic = new Dictionary<string, Sprite>();

    /// <summary>
    /// 当前对话索引值
    /// </summary>
    public int dialogIndex;

    /// <summary>
    /// 对话文本按行分割
    /// </summary>
    public string[] dialogRows;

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
    [Header("文本显示设置")]
    [SerializeField] private float textSpeed = 0.05f; // 每个字符显示的时间间隔
    private bool isTyping = false; // 是否正在显示文本
    private string currentDialogText = ""; // 当前要显示的完整文本
    private Coroutine typingCoroutine; // 打字效果的协程引用

    void Start()
    {
        ReadText(dialogDataFile);
        dialogIndex = 0;
        ShowDiaLogRow();
    }

    //更新文本信息
    public void UpdateText(string _name, string _text)
    {
        nameText.text = _name;
        currentDialogText = _text;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        
        // 开始新的打字效果
        typingCoroutine = StartCoroutine(TypeText(_text));
    }

    private IEnumerator TypeText(string _text)
    {
        isTyping = true;
        dialogText.text = "";
        
        foreach (char letter in _text.ToCharArray())
        {
            dialogText.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }
        
        isTyping = false;
    }

    //更新图片信息
    public void UpdateImage(string _name)
    {
        image.sprite = imageDic[_name];
    }

    public void ReadText(TextAsset _textAsset)
    {
        dialogRows = _textAsset.text.Split('\n').Skip(1).ToArray();//以换行来分割
        Debug.Log("读取成功");
    }

    public void ShowDiaLogRow()
    {
        string[] cells = dialogRows[dialogIndex].Split(',');
        if (cells[0] == "#" && int.Parse(cells[1]) == dialogIndex)
        {
            UpdateText(cells[2], cells[3]);
            // UpdateImage(cells[2]);
            dialogIndex = int.Parse(cells[4]);
            next.gameObject.SetActive(true);
        }
        else if (cells[0] == "&" && int.Parse(cells[1]) == dialogIndex)
        {
            next.gameObject.SetActive(false);//隐藏原来的按钮
            GenerateOption(dialogIndex);
        }
        else if (cells[0] == "END" && int.Parse(cells[1]) == dialogIndex)
        {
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
            // 否则显示下一行对话
            ShowDiaLogRow();
        }
    }

    public void CompleteTextDisplay()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        dialogText.text = currentDialogText;
        isTyping = false;
    }

    public void GenerateOption(int _index)//生成按钮
    {
        string[] cells = dialogRows[_index].Split(',');
        if (cells[0] == "&")
        {
            GameObject button = Instantiate(optionButton, buttonGroup);
            //绑定按钮事件
            button.GetComponentInChildren<TMP_Text>().text = cells[3];
            button.GetComponent<Button>().onClick.AddListener(delegate
            {
                OnOptionClick(int.Parse(cells[4]));
            }
            );
            GenerateOption(_index + 1);
        }
    }

    public void OnOptionClick(int _id)
    {
        dialogIndex = _id;
        ShowDiaLogRow();
        for (int i = 0; i < buttonGroup.childCount; i++)
        {
            Destroy(buttonGroup.GetChild(i).gameObject);
        }
    }
}