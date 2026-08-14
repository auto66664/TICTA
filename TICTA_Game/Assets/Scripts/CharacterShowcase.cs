using UnityEngine;

// หมุนโชว์ตัวละครหน้า Home
// - autoRotate: หมุนเองช้าๆ ตลอด
// - allowDrag: ลากเมาส์/นิ้วเพื่อหมุนเองได้ (ปล่อยแล้วค่อยหมุนต่อ)
public class CharacterShowcase : MonoBehaviour
{
    [Header("Auto Rotate")]
    [SerializeField] private bool autoRotate = true;
    [SerializeField] private float autoRotateSpeed = 20f;   // องศา/วินาที

    [Header("Drag To Rotate")]
    [SerializeField] private bool allowDrag = true;
    [SerializeField] private float dragSpeed = 0.3f;        // ความไวตอนลาก
    [SerializeField] private float resumeDelay = 2f;        // ปล่อยกี่วิถึงหมุนเองต่อ

    private bool isDragging = false;
    private float lastMouseX = 0f;
    private float idleTimer = 0f;

    private void Update()
    {
        if (allowDrag)
            HandleDrag();

        // หมุนเองเมื่อไม่ได้ลาก และครบเวลารอ
        if (autoRotate && !isDragging && idleTimer >= resumeDelay)
        {
            transform.Rotate(Vector3.up, autoRotateSpeed * Time.deltaTime, Space.World);
        }
        else if (!isDragging)
        {
            idleTimer += Time.deltaTime;
        }
    }

    private void HandleDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMouseX = Input.mousePosition.x;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            idleTimer = 0f; // เริ่มนับเวลารอใหม่
        }

        if (isDragging)
        {
            float deltaX = Input.mousePosition.x - lastMouseX;
            transform.Rotate(Vector3.up, -deltaX * dragSpeed, Space.World);
            lastMouseX = Input.mousePosition.x;
        }
    }
}
