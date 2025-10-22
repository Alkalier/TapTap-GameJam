using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedicalBook : NormalSceneItem
{
    protected override void InitializeInteract()
    {
        OnInteract.AddListener(MedicalBookInteract);
    }
    private void MedicalBookInteract()
    {
        
    }
}
