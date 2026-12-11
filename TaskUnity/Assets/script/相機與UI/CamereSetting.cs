using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamereSetting : MonoBehaviour
{
    private Camera mainCamera;
    private float baseVertical;
    private float baseHorizontal;
    private float baseAspect;

    [Header("基準解析度")]
    [SerializeField] private float referenceWidth;
    [SerializeField] private float referenceHeight;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        baseAspect = referenceWidth / referenceHeight;

        baseVertical = mainCamera.fieldOfView;//紀錄垂直視野
        baseHorizontal = Camera.VerticalToHorizontalFieldOfView(baseVertical, baseAspect);//紀錄水平視野
    }

    // Update is called once per frame
    void Update()
    {
        if (Screen.height <= 0) return;

        float currentAspect = (float)Screen.width / Screen.height;


        if (currentAspect >= baseAspect)
        {
            mainCamera.fieldOfView = baseVertical;
        }
        else
        {
            mainCamera.fieldOfView = Camera.HorizontalToVerticalFieldOfView(baseHorizontal, currentAspect);
        }

    }
}
