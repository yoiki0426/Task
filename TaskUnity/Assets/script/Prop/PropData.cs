using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Data",menuName ="PropBuilder/Prop Data")]
public class PropData : ScriptableObject
{
    [Header("UI 內容")]
    public string Name;
    public Sprite Icon;

    [Header("3D 物件")]
    public GameObject PropPrefab;
}
