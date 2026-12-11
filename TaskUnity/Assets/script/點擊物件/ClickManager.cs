using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class ClickManager : MonoBehaviour
{
    [Header("射線設定")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask propLayer;

    private PlacedProp SelectedProp;

    public static event Action<PlacedProp> PropSelected;
    public static event Action PropDeselected;

    private readonly List<RaycastResult> uiRaycast = new List<RaycastResult>(); 
    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current.IsPointerOverGameObject())
        {
            if (!IsDeleteMenu())
            {
                DeselectProp();
            }
            return; 
        }

        DetectPropClick();
    }
    private bool IsDeleteMenu()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        uiRaycast.Clear();
       
        EventSystem.current.RaycastAll(pointerData, uiRaycast);

        foreach (RaycastResult result in uiRaycast)
        {
            if (result.gameObject.GetComponentInParent<PropClickMenu>() != null)
            {
                return true;
            }
        }

        return false;
    }
    private void DetectPropClick()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, propLayer))
        {
            PlacedProp prop = hit.collider.GetComponentInParent<PlacedProp>();// 抓父物件
            if (prop != null)
            {
                SelectProp(prop);
                return;
            }
        }

        DeselectProp();// 取消選取
    }

    public void SelectProp(PlacedProp prop)
    {
        SelectedProp = prop;
        PropSelected?.Invoke(prop);
    }

    public void DeselectProp()
    {
        if (SelectedProp == null) return;
        SelectedProp = null;
        PropDeselected?.Invoke();
    }
}

