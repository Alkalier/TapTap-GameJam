using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Flag", menuName = "Flag/New Flag")]
public class Flag : ScriptableObject
{
    [TextArea]public string FlagId;
    public bool isReached { get; private set; }
    public void ReachFlag()
    {
        isReached = true;
    }
    public void Reset()
    {
        isReached = false;
    }
}
