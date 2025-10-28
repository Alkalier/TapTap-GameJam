using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class QiOldNoteBook : HotspotSceneItem
{
    public GameObject NotebookFeature01;
    public GameObject NotebookFeature02;
    protected override void InitializeState()
    {
        base.InitializeState();
        if (GameStateManager.Instance.GetCurrentGameState() == 1 ||
            GameStateManager.Instance.GetCurrentGameState() == 4)
        {
            if (SceneManager.GetActiveScene().name != "Qi's Room") Hide();
        }
        else
        {
            if (SceneManager.GetActiveScene().name != "Li's Room") Hide();
        }
    }
    public override void Interact()
    {
        base.Interact();
        WwiseManager.PlaySfxOnly(WwiseEvents.Book);
    }
    protected override void UpdateState()
    {
        base.UpdateState();
        if (currentState == 0) obj = NotebookFeature01;
        else if(currentState == 1) obj = NotebookFeature02;
    }
    protected override void InitializeInteracts()
    {
        OnInteracts.Add(new UnityEvent());
        OnInteracts.Add(new UnityEvent());
        OnInteracts[0].AddListener(FirstStage);
        OnInteracts[0].AddListener(SecondStage);
    }
    private void FirstStage()
    {
        //TODO:NotebookFeature01特写出现在屏幕上
    }
    private void SecondStage()
    {
        //TODO:NotebookFeature02特写出现在屏幕上
    }
}
