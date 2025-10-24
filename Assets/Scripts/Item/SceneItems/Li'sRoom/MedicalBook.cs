using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MedicalBook : NormalSceneItem
{
    public void Awake()
    {
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "Li's Room") gameObject.SetActive(false);
        }
        else
        {
            if(SceneManager.GetActiveScene().name != "Moao's Room") gameObject.SetActive(false);
        }
    }
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(MedicalBookInteract);
    }
    private void MedicalBookInteract()
    {
        
    }
}
