using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropClickMenu : MonoBehaviour
{
    [Header("基礎設定")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform Rect;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("顯示位置設定")]
    [SerializeField] private float horizontalSet = 100f;// 左右偏移量

    private PlacedProp placedProp;

  
    private void OnEnable()
    {
        ClickManager.PropSelected += PropSelected;
        ClickManager.PropDeselected += HideMenu;
    }

    private void OnDisable()
    {
        ClickManager.PropSelected -= PropSelected;
        ClickManager.PropDeselected -= HideMenu;
    }

    private void PropSelected(PlacedProp Prop)
    {
        placedProp = Prop;
        MenuPosition();
        ShowMenu(true);
    }

    private void MenuPosition()
    {
        Vector3 screenPos = mainCamera.WorldToScreenPoint(placedProp.transform.position);

        float offsetX = (screenPos.x > Screen.width * 0.5f) ? -horizontalSet : horizontalSet;// 確認物件位置給，給UI偏左或右
        Vector3 targetScreenPos = new Vector3(screenPos.x + offsetX, screenPos.y, 0f);

        Rect.position = targetScreenPos;
    }

    public void DeleteClicked()
    {
        placedProp.Delete();
        HideMenu();
    }

    private void HideMenu()
    {
        ShowMenu(false);
    }

    private void ShowMenu(bool show)
    {
        canvasGroup.alpha = show? 1f:0f;
        canvasGroup.blocksRaycasts = show;
        canvasGroup.interactable = show;
    }

}
