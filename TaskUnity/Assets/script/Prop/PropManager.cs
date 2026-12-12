using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PropManager : MonoBehaviour
{
    [Header("場景與射線設定")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask GroundLayer; // 只偵測「地面」的 Layer
    [SerializeField] private float floatHeight = 3.5f; // 拖曳時道具懸浮在曲面上的高度

    private PropData currentPropData;
    private GameObject previewObject;
    [SerializeField] private bool isValidPlacement = false;  //是否能放置道具
    private Vector3 targetPosition;
    private Vector3 targetNormal = Vector3.up;
    private float lastHoverY; // 記錄最後一次的懸浮高度

    [Header("曲面防抖動設定")]
    [SerializeField] private float sampleRadius = 0.5f;      // 取樣範圍半徑（越大越能忽略小起伏）
    [SerializeField] private float rotateSmoothSpeed = 10f;  // 旋轉平滑速度
    [SerializeField] private float moveSmoothSpeed = 10f;  //拖曳時移動的平滑，越小越慢
    private Vector3 targetHoverPos;
    private Quaternion targetRotation = Quaternion.identity;

    [Header("指引線設定")]
    [SerializeField] private LineRenderer DropLine;
    [SerializeField] private Transform DropPoint;

    [Header("掉落設定")]
    [SerializeField]
    private float DropTime = 0.18f;

    private void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    //  監聽 PropSlot 的拖曳事件
    private void OnEnable()
    {
        PropSlot.OnPropBeginDrag += HandleBeginDrag;
        PropSlot.OnPropDrag += HandleDrag;
        PropSlot.OnPropEndDrag += HandleEndDrag;
    }
    private void OnDisable()
    {
        PropSlot.OnPropBeginDrag -= HandleBeginDrag;
        PropSlot.OnPropDrag -= HandleDrag;
        PropSlot.OnPropEndDrag -= HandleEndDrag;
    }

    private void Update()
    {
        if (previewObject == null) return;

        previewObject.transform.position = Vector3.Lerp(
            previewObject.transform.position,
            targetHoverPos,
            Time.deltaTime * moveSmoothSpeed
        ); // 移動平滑
        

        previewObject.transform.rotation = Quaternion.Slerp(
            previewObject.transform.rotation,
            targetRotation,
            Time.deltaTime * rotateSmoothSpeed
        ); // 旋轉平滑

        UpdateDropLine();
    }

    private void HandleBeginDrag(PropData data)
    {
        if (data == null || data.PropPrefab == null) return;

        currentPropData = data;
        previewObject = Instantiate(data.PropPrefab);


        SetCollidersEnabled(previewObject, false);   // 暫時關閉預覽物件的 Collider，避免干擾射線偵測
        lastHoverY = floatHeight;
        targetHoverPos = previewObject.transform.position;
    }

    private void HandleDrag(PointerEventData eventData)
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            isValidPlacement = false;
            return;
        }
        if (previewObject == null) return;

        Ray ray = mainCamera.ScreenPointToRay(eventData.position); //把滑鼠轉換成射線

        if ( Physics.Raycast(ray, out RaycastHit hit, 1000f, GroundLayer))
        {
            isValidPlacement = true; 
            targetPosition = hit.point;
            targetNormal = GetAverageNormal(hit.point, hit.normal);

            
            targetHoverPos = targetPosition + Vector3.up * floatHeight;
            lastHoverY = targetHoverPos.y; // 持續更新最後的懸浮高度
            targetRotation = Quaternion.FromToRotation(Vector3.up, targetNormal);
        }
        else
        {
            isValidPlacement = false;  
            targetRotation = Quaternion.identity; // 讓物件回歸水平

            Plane fallbackPlane = new Plane(Vector3.up, new Vector3(0f, lastHoverY, 0f));  //建立 lastHoverY 高度的平面
            if (fallbackPlane.Raycast(ray, out float enter))
            {
                targetHoverPos = ray.GetPoint(enter);
            }
            // 計算跟滑鼠的Ray相交的位置
        }
    }

    private void HandleEndDrag(PointerEventData eventData)
    {
        if (previewObject == null) return;

        if (isValidPlacement)
        {
            Quaternion targetRotation = Quaternion.FromToRotation(Vector3.up, targetNormal);

            StartCoroutine(DropPropAnimation(previewObject, targetPosition, targetRotation));
        }
        else
        {
            Destroy(previewObject);
        }

        //初始化數值
        previewObject = null;
        currentPropData = null;
        isValidPlacement = false;
        DropLine.enabled = false;
        DropPoint.gameObject.SetActive(false);
    }

    private void SetCollidersEnabled(GameObject obj, bool state)
    {
        foreach (Collider col in obj.GetComponentsInChildren<Collider>())
        {
            col.enabled = state;
        }
    }

    private Vector3 GetAverageNormal(Vector3 centerPoint, Vector3 centerNormal)
    {
        Vector3 sumNormal = centerNormal;  //sumNormal->加總所有點的位置，先放入中心射線
        int hitCount = 1;  //點的數量

        Vector3[] offsets = new Vector3[]
        {
        Vector3.forward * sampleRadius,
        Vector3.back * sampleRadius,
        Vector3.left * sampleRadius,
        Vector3.right * sampleRadius
        };

        foreach (Vector3 offset in offsets)
        {
            // 在新的點上打射線
            Vector3 rayOrigin = centerPoint + offset + Vector3.up * 5f;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit sampleHit, 10f, GroundLayer))
            {
                sumNormal += sampleHit.normal;
                hitCount++;
            }
        }

        return (sumNormal / hitCount).normalized;
    }

    private IEnumerator DropPropAnimation(GameObject prop, Vector3 endPos, Quaternion endRot)
    {
        Vector3 startPos = prop.transform.position;
        Quaternion startRot = prop.transform.rotation;
        float elapsed = 0f;

        while (elapsed < DropTime)
        {
            if (prop == null) yield break; 

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / DropTime);
            float gravityT = t * t; 

            prop.transform.position = Vector3.Lerp(startPos, endPos, gravityT);
            prop.transform.rotation = Quaternion.Slerp(startRot, endRot, t);

            yield return null;
        }
        
        if (prop != null)
        {
            prop.transform.position = endPos;
            prop.transform.rotation = endRot;
            SetCollidersEnabled(prop, true);
        }
    }

    private void UpdateDropLine()
    {
        if (DropLine == null) return;
      //  DropLine.enabled = true;
        DropLine.enabled = isValidPlacement;

        if (isValidPlacement)
        {
            DropLine.SetPosition(0, previewObject.transform.position);
            DropLine.SetPosition(1, targetPosition);
        }

        if (DropPoint != null)
        {
            DropPoint.gameObject.SetActive(isValidPlacement);
            if (isValidPlacement)
            {
                DropPoint.position = targetPosition + targetNormal * 0.07f;
                DropPoint.rotation = Quaternion.FromToRotation(Vector3.up, targetNormal);
            }
        }
    }
}

