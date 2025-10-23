using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class PasswordUI : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Transform packageItemGroup;
    public int passwordLength = 4;
    public string truePassword;
    private StringBuilder currentPassword = new StringBuilder();

    void Awake()
    {
        Init();
    }

    private void Init()
    {
        for (int i = 0; i < 10; i++)
        {
            int currentIndex = i;
            packageItemGroup.GetChild(i).GetComponent<Button>().onClick.AddListener(delegate
            {
                if (currentPassword.Length < passwordLength)
                {
                    currentPassword.Append(((currentIndex + 1) % 10).ToString());
                    text.text = currentPassword.ToString();    
                }
            }
            );
        }

        packageItemGroup.GetChild(10).GetComponent<Button>().onClick.AddListener(delegate
            {
                text.text.Remove(text.text.Length - 1, 1);
            }
            );

        packageItemGroup.GetChild(11).GetComponent<Button>().onClick.AddListener(delegate
            {
                if (text.text == truePassword)
                {
                    Debug.Log("密码正确！");
                    // 执行解锁成功逻辑
                }
                else
                {
                    Debug.Log("密码错误！");
                    // 执行错误反馈
                    text.text = ""; // 清空输入
                }
            }
            );
    }

    public void OnBackgroundClick()
    {
        gameObject.SetActive(false);
    }
}
