using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// กด Edit Profile -> เปิด popup แก้ข้อมูล -> กด Save -> อัปเดตทุก display
// ค่าถูกเก็บใน PlayerPrefs เปิดเกมใหม่ก็ยังอยู่
public class ProfileEditor : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button editProfileButton;   // Edit_Profile (button) — เปิด popup
    [SerializeField] private Button saveButton;          // ปุ่ม Save ใน popup
    [SerializeField] private Button cancelButton;        // ปุ่ม Cancel ใน popup (ไม่ใส่ก็ได้)

    [Header("Popup")]
    [SerializeField] private GameObject editPanel;       // ตัว popup ทั้งก้อน (ปิดไว้ตอนเริ่ม)
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField ageInput;
    [SerializeField] private TMP_InputField GenderInput;
    [SerializeField] private TMP_InputField FullnameInput;
    [SerializeField] private TMP_InputField DateBirthInput;
    [SerializeField] private TMP_InputField EmailInput;
    [SerializeField] private TMP_InputField PhoneInput;
    [SerializeField] private TMP_InputField AddressInput;
    [SerializeField] private TMP_InputField SymptonInput;

    [Header("Displays — ช่องที่ต้องเปลี่ยนตาม")]
    [SerializeField] private TMP_Text usernameDisplay;       // Username (หน้า Profile)
    [SerializeField] private TMP_Text ageDisplay;            // Age_Display (หน้า Profile)
    [SerializeField] private TMP_Text homeUsernameDisplay;   // UserName_Display (หน้า Home)
    [SerializeField] private TMP_Text GenderDisplay;
    [SerializeField] private TMP_Text FullnameDisplay;
    [SerializeField] private TMP_Text DateBirthDisplay;
    [SerializeField] private TMP_Text EmailDisplay;
    [SerializeField] private TMP_Text PhoneDisplay;
    [SerializeField] private TMP_Text AddressDisplay;
    [SerializeField] private TMP_Text SymptonDisplay;

    [Header("Options")]
    [SerializeField] private string homePrefix = "";     // ใส่ให้ตรงกับ HomePageController ถ้ามี prefix

    // ชื่อ key ที่ใช้เก็บใน PlayerPrefs
    private const string KeyName = "userName";
    private const string KeyAge = "userAge";
    private const string KeyGender = "userGender";
    private const string KeyFullname = "userFullname";
    private const string KeyDateBirth = "userDateBirth";
    private const string KeyEmail = "userEmail";
    private const string KeyPhone = "userPhone";
    private const string KeyAddress = "userAddress";
    private const string KeySympton = "userSympton";

    // จับคู่ input + display + key ไว้ที่เดียว
    private class Field
    {
        public TMP_InputField input;
        public TMP_Text display;
        public string key;

        public Field(TMP_InputField input, TMP_Text display, string key)
        {
            this.input = input;
            this.display = display;
            this.key = key;
        }
    }

    private List<Field> fields;

    private void Awake()
    {
        // เพิ่มช่องใหม่ในอนาคต -> เติมอีก 1 บรรทัดตรงนี้พอ
        fields = new List<Field>
        {
            new Field(usernameInput,  usernameDisplay,  KeyName),
            new Field(ageInput,       ageDisplay,       KeyAge),
            new Field(GenderInput,    GenderDisplay,    KeyGender),
            new Field(FullnameInput,  FullnameDisplay,  KeyFullname),
            new Field(DateBirthInput, DateBirthDisplay, KeyDateBirth),
            new Field(EmailInput,     EmailDisplay,     KeyEmail),
            new Field(PhoneInput,     PhoneDisplay,     KeyPhone),
            new Field(AddressInput,   AddressDisplay,   KeyAddress),
            new Field(SymptonInput,   SymptonDisplay,   KeySympton),
        };

        if (editProfileButton != null) editProfileButton.onClick.AddListener(OpenPanel);
        if (saveButton != null) saveButton.onClick.AddListener(Save);
        if (cancelButton != null) cancelButton.onClick.AddListener(ClosePanel);

        if (editPanel != null) editPanel.SetActive(false); // ซ่อน popup ตอนเริ่ม

        RefreshDisplays(); // แสดงค่าที่เคยเก็บไว้
    }

    // เปิด popup พร้อมเติมค่าปัจจุบันลงในทุกช่องกรอก
    public void OpenPanel()
    {
        foreach (Field f in fields)
        {
            if (f.input != null)
                f.input.text = PlayerPrefs.GetString(f.key, "");
        }

        if (editPanel != null) editPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        if (editPanel != null) editPanel.SetActive(false);
    }

    // กด Save -> บันทึกทุกช่อง + อัปเดต display
    public void Save()
    {
        foreach (Field f in fields)
        {
            if (f.input == null) continue;
            PlayerPrefs.SetString(f.key, f.input.text.Trim());
        }

        PlayerPrefs.Save();

        RefreshDisplays();
        ClosePanel();
    }

    // อ่านค่าจาก PlayerPrefs แล้วยิงลงทุก display
    private void RefreshDisplays()
    {
        foreach (Field f in fields)
        {
            if (f.display != null)
                f.display.text = PlayerPrefs.GetString(f.key, "");
        }

        // หน้า Home ใช้ชื่อเดียวกับ username แต่ใส่ prefix ได้
        // (set ได้แม้หน้า Home ถูกปิดอยู่)
        if (homeUsernameDisplay != null)
            homeUsernameDisplay.text = homePrefix + PlayerPrefs.GetString(KeyName, "");
    }
}
