using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class TabBarVisibility : MonoBehaviour
{
    [Header("ถ้าหน้าใดหน้าหนึ่งในนี้เปิดอยู่ ให้ซ่อน TabUIBar")]
    [SerializeField] private GameObject[] hideOnPages; // ใส่ Login_Page, Signin_Page

    private Canvas canvas;
    private GraphicRaycaster raycaster;

    void Awake()
    {
        canvas = GetComponent<Canvas>();
        raycaster = GetComponent<GraphicRaycaster>();
    }

    void LateUpdate()
    {
        bool shouldHide = false;
        for (int i = 0; i < hideOnPages.Length; i++)
        {
            if (hideOnPages[i] != null && hideOnPages[i].activeInHierarchy)
            {
                shouldHide = true;
                break;
            }
        }

        // ปิดที่ Canvas ไม่ใช่ SetActive ตัว GameObject
        // เพราะถ้าปิด GameObject ตัวเอง สคริปต์นี้จะหยุดทำงานและเปิดกลับมาไม่ได้
        if (canvas.enabled == !shouldHide) return;

        canvas.enabled = !shouldHide;
        if (raycaster != null) raycaster.enabled = !shouldHide;
    }
}
