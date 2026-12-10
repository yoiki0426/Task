using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class PropSlot : MonoBehaviour,IBeginDragHandler, IDragHandler, IEndDragHandler
{

   [Header("Slot元件")]
    public Image icon;
    public Text nameText;

    private PropData currentData;

    //廣播事件
    public static event Action<PropData> OnPropBeginDrag;
    public static event Action<PointerEventData> OnPropDrag;
    public static event Action<PointerEventData> OnPropEndDrag;
    public void Setup(PropData data)
    {
        currentData = data;

        if (icon != null) icon.sprite = data.Icon;
        if (nameText != null) nameText.text = data.Name;
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentData != null)
            OnPropBeginDrag?.Invoke(currentData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        OnPropDrag?.Invoke(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        OnPropEndDrag?.Invoke(eventData);
    }

}
