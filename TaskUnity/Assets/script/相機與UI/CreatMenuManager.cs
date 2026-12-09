using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatMenuManager : MonoBehaviour
{
    public Animator animator;
    public GameObject menu;
    bool CreatOpen = false;
    Coroutine closeCoroutine;
    public GameObject openButton;
    public GameObject closeButton;
    public void OpenMenu()
    {
        menu.SetActive(true);
        CreatOpen = true;
        animator.SetBool("CreatOpen", CreatOpen);
        Invoke(nameof(MenuDelay), 0.4f);
    }

    public void CloseMenu()
    {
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
            menu.SetActive(false);
        }
        else
        {
            closeButton.SetActive(true);
            openButton.SetActive(false);
        }

    }
}
