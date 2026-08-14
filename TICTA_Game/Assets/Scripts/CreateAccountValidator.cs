using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ตรวจสอบรหัสผ่านตอนกดปุ่ม Create Account
// - ถ้ารหัสไม่ผ่านเกณฑ์ -> แสดงข้อความที่ AlertPassword
// - ถ้าผ่าน -> ซ่อน AlertPassword แล้วทำขั้นตอนต่อไป
public class CreateAccountValidator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_InputField passwordInput;   // ลาก Password_input มาใส่
    [SerializeField] private TMP_Text alertPassword;         // ลาก AlertPassword มาใส่
    [SerializeField] private Button createAccountButton;     // ลาก CreateAccount_button มาใส่

    [Header("Rules")]
    [SerializeField] private int minLength = 8;              // ความยาวขั้นต่ำ
    [SerializeField] private bool requireLetterAndNumber = true; // ต้องมีทั้งตัวอักษรและตัวเลข

    private void Awake()
    {
        // ซ่อนข้อความเตือนไว้ก่อนเสมอ
        HideAlert();

        // ผูกปุ่มให้เรียก OnCreateAccountClicked อัตโนมัติ (ไม่ต้องไปลากใน OnClick เอง)
        if (createAccountButton != null)
            createAccountButton.onClick.AddListener(OnCreateAccountClicked);
    }

    // เรียกตอนกดปุ่ม Create Account
    public void OnCreateAccountClicked()
    {
        string password = passwordInput != null ? passwordInput.text : string.Empty;

        if (!IsPasswordValid(password, out string message))
        {
            ShowAlert(message);
            return;
        }

        HideAlert();

        // ---- ผ่านเกณฑ์แล้ว: ทำขั้นตอนสมัครสมาชิกต่อจากตรงนี้ ----
        Debug.Log("Password OK -> proceed to create account");
    }

    // ตรวจกฎรหัสผ่าน คืน false พร้อมข้อความถ้าไม่ผ่าน
    private bool IsPasswordValid(string password, out string message)
    {
        if (string.IsNullOrEmpty(password))
        {
            message = "กรุณากรอกรหัสผ่าน";
            return false;
        }

        if (password.Length < minLength)
        {
            message = $"รหัสผ่านต้องมีอย่างน้อย {minLength} ตัวอักษร";
            return false;
        }

        if (requireLetterAndNumber)
        {
            bool hasLetter = false, hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }

            if (!hasLetter || !hasDigit)
            {
                message = "รหัสผ่านต้องมีทั้งตัวอักษรและตัวเลข";
                return false;
            }
        }

        message = string.Empty;
        return true;
    }

    private void ShowAlert(string message)
    {
        if (alertPassword == null) return;
        alertPassword.text = message;
        alertPassword.gameObject.SetActive(true);
    }

    private void HideAlert()
    {
        if (alertPassword == null) return;
        alertPassword.gameObject.SetActive(false);
    }
}
