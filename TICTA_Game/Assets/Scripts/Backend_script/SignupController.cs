using UnityEngine;
using UnityEngine.UI;
using TMPro;

// คุมหน้า Signin_Page: ตรวจข้อมูล -> ยิง register -> ไปหน้า Home
// ** ใส่ component นี้แทน CreateAccountValidator เพื่อไม่ให้ปุ่มถูกผูก 2 ที่ **
public class SignupController : MonoBehaviour
{
    [Header("API")]
    [SerializeField] private AuthApi authApi;

    [Header("Inputs")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;

    [Header("UI")]
    [SerializeField] private TMP_Text alertText;            // AlertPassword (ใช้โชว์ error ทุกแบบ)
    [SerializeField] private Button createAccountButton;

    [Header("Navigation")]
    [SerializeField] private GameObject signinPage;         // หน้านี้ (ปิดเมื่อสำเร็จ)
    [SerializeField] private GameObject homePage;           // ไปหน้านี้เมื่อสำเร็จ

    [Header("Rules")]
    [SerializeField] private int minPasswordLength = 8;

    private void Awake()
    {
        HideAlert();
        if (createAccountButton != null)
            createAccountButton.onClick.AddListener(OnCreateAccountClicked);
    }

    public void OnCreateAccountClicked()
    {
        string name = nameInput != null ? nameInput.text.Trim() : "";
        string email = emailInput != null ? emailInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";

        // --- ตรวจฝั่ง client ก่อน (ลดการยิงไป server โดยไม่จำเป็น) ---
        if (string.IsNullOrEmpty(name)) { ShowAlert("กรุณากรอกชื่อ"); return; }
        if (!IsValidEmail(email)) { ShowAlert("อีเมลไม่ถูกต้อง"); return; }
        if (password.Length < minPasswordLength)
        {
            ShowAlert($"รหัสผ่านต้องมีอย่างน้อย {minPasswordLength} ตัวอักษร");
            return;
        }

        HideAlert();
        SetInteractable(false); // กันกดซ้ำระหว่างรอ server

        authApi.Register(name, email, password,
            onSuccess: res =>
            {
                SetInteractable(true);
                SaveSession(res);
                GoToHome();
            },
            onError: msg =>
            {
                SetInteractable(true);
                ShowAlert(msg); // เช่น "email already registered"
            });
    }

    private void SaveSession(AuthResponse res)
    {
        PlayerPrefs.SetString("userId", res.id);
        PlayerPrefs.SetString("userName", res.name);
        PlayerPrefs.SetString("userEmail", res.email);
        PlayerPrefs.Save();
    }

    private void GoToHome()
    {
        if (signinPage != null) signinPage.SetActive(false);
        if (homePage != null) homePage.SetActive(true);
    }

    private bool IsValidEmail(string email)
    {
        return !string.IsNullOrEmpty(email)
            && System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
    }

    private void SetInteractable(bool value)
    {
        if (createAccountButton != null) createAccountButton.interactable = value;
    }

    private void ShowAlert(string message)
    {
        if (alertText == null) return;
        alertText.text = message;
        alertText.gameObject.SetActive(true);
    }

    private void HideAlert()
    {
        if (alertText != null) alertText.gameObject.SetActive(false);
    }
}
