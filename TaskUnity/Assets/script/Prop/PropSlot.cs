using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PropSlot : MonoBehaviour
{
   [Header("Slot¤¸¥ó")]
    public Image icon;
    public Text nameText;

    private PropData currentData;

    public void Setup(PropData data)
    {
        currentData = data;

        if (icon != null) icon.sprite = data.Icon;
        if (nameText != null) nameText.text = data.Name;
        
    }

    public GameObject GetPropPrefab()
    {
        return currentData != null ? currentData.PropPrefab : null;
    }

}
