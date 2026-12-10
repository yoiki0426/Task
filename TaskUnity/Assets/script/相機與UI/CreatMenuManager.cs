using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CreatMenuManager : MonoBehaviour
{
    [Header("選單相關")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject menu;
    bool CreatOpen = false;
    Coroutine closeCoroutine;
    public GameObject openButton;
    public GameObject closeButton;

    [Header("Slot生成相關")]
    [SerializeField] private PropSlot slotPrefab; //空solt
    [SerializeField] private Transform slotGUI;
    List<PropData> propList = new List<PropData>();

    private void OnEnable()
    {
        PropSlot.OnPropBeginDrag += HandleBeginDrag;
        PropSlot.OnPropEndDrag += HandleEndDrag;
    }
    #region 監聽拖曳物件並開關選單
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
        if (!CreatOpen)
        {
            closeButton.SetActive(false);
            openButton.SetActive(true);
        }
        else
        {
            closeButton.SetActive(true);
            openButton.SetActive(false);
        }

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
