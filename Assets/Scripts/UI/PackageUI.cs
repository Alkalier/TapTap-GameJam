using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageUI : MonoBehaviour
{
    public static PackageUI Instance;
    [SerializeField] public TextMeshProUGUI packageItemText;
    [SerializeField] public Button itemUseButton;
    [SerializeField] public Image backgroundImage;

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
        }
    }

    private void UpdateUI()
    {
        
    }

    public void OnBackgroundClick()
    {
        itemUseButton.gameObject.SetActive(false);
    }
}
