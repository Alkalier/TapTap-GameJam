using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class QiOldNoteBook : HotspotSceneItem
{
    public GameObject NotebookFeature01;
    public GameObject NotebookFeature02;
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
