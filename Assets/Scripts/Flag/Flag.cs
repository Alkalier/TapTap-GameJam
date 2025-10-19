using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Flag", menuName = "Flag/New Flag")]
public class Flag : ScriptableObject
{
    [TextArea]public string FlagId;
}
