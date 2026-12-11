using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CreatMenuManager : MonoBehaviour
{
    [Header("選單相關")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject menu;
    private bool CreatOpen = false;
    private Coroutine closeCoroutine;
    public GameObject openButton;
    public GameObject closeButton;

    [Header("Slot生成相關")]
    [SerializeField] private PropSlot slotPrefab; //空solt
    [SerializeField] private Transform slotGUI;
    private List<PropData> propList = new List<PropData>();

    #region 監聽拖曳物件並開關選單
    private void OnEnable()
    {
        PropSlot.OnPropBeginDrag += HandleBeginDrag;
        PropSlot.OnPropEndDrag += HandleEndDrag;
        ClickManager.PropSelected += PropSelected;
    }
    private void OnDisable()
    {
        PropSlot.OnPropBeginDrag -= HandleBeginDrag;
        PropSlot.OnPropEndDrag -= HandleEndDrag;
    }
    private void Start()
    {
        propList = new List<PropData>(Resources.LoadAll<PropData>("PropList"));
        GenerateSlots();
    }
    private void HandleBeginDrag(PropData data) => CloseMenu();
    private void HandleEndDrag(PointerEventData eventData) => OpenMenu();
    private void PropSelected(PlacedProp placedProp) => CloseMenu();
    #endregion

    #region 開啟/關閉選單
    public void OpenMenu()
    {
        CancelInvoke(nameof(MenuDelay));

        CreatOpen = true;
        animator.SetBool("CreatOpen", CreatOpen);
        Invoke(nameof(MenuDelay), 0.4f);
    }

    public void CloseMenu()
    {
        CancelInvoke(nameof(MenuDelay));

        CreatOpen = false;
        animator.SetBool("CreatOpen", CreatOpen);
        Invoke(nameof(MenuDelay), 0.5f);
    }
    void MenuDelay()
    {
        closeButton.SetActive(CreatOpen);
        openButton.SetActive(!CreatOpen);
    }
    #endregion

    #region 生成Solt

    private void GenerateSlots()
    {
        foreach (PropData data in propList)
        {
            PropSlot newSlot = Instantiate(slotPrefab, slotGUI);
            newSlot.Setup(data);
        }
    }

    #endregion
}
