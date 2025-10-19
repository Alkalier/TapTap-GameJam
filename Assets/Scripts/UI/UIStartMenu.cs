using UnityEngine;
using UnityEngine.UI;

public class UIStartMenu : MonoBehaviour
{
    [Header("按钮绑定")]
    [SerializeField] private Button startBtn;
    [SerializeField] private Button settingBtn;
    [SerializeField] private Button quitBtn;

    private void Awake()
    {
        startBtn.onClick.AddListener(OnStartGameClicked);
        quitBtn.onClick.AddListener(OnQuitClicked);
    }

    private void OnStartGameClicked()
    {
        SceneController.instance.LoadSceneWithLoading("GameScene");
        gameObject.SetActive(false);
    }

    private void OnQuitClicked()
    {
        UIManager.ShowFailTip("确定要退出吗？（按ESC取消）");
    }
}