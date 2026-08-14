using System.IO;
using UnityEngine;
using UnityEngine.UI;

// กดปุ่ม Edit Profile -> เลือกรูปจากเครื่อง -> แสดงเป็นรูปโปรไฟล์ (ทุกที่ที่ตั้งไว้)
// รูปถูกเซฟไว้ เปิดเกมใหม่ก็ยังอยู่
public class ProfileImagePicker : MonoBehaviour
{
    [Header("Button")]
    [SerializeField] private Button editProfileButton;   // ปุ่ม Edit_Profile

    [Header("Targets — รูปทุกช่องที่ต้องเปลี่ยนตาม")]
    [Tooltip("ลากช่องรูปทั้งหมดมาใส่ เช่น Edit_Profile_User (Photo) และ Profile_User (Photo) หน้า Home")]
    [SerializeField] private Image[] targetImages;

    [Header("Options")]
    [SerializeField] private bool saveToDisk = true;     // จำรูปไว้หลังปิดเกม

    private const string FileName = "profile.png";
    private string SavePath => Path.Combine(Application.persistentDataPath, FileName);

    private void Awake()
    {
        if (editProfileButton != null)
            editProfileButton.onClick.AddListener(OnEditProfileClicked);

        LoadSavedImage(); // โหลดรูปเดิม (ถ้ามี)
    }

    public void OnEditProfileClicked()
    {
        string path = WindowsFileDialog.OpenImageFile();
        if (string.IsNullOrEmpty(path)) return;   // กดยกเลิก

        if (!File.Exists(path))
        {
            Debug.LogWarning($"ไม่พบไฟล์: {path}");
            return;
        }

        byte[] data = File.ReadAllBytes(path);
        ApplyImage(data);

        if (saveToDisk)
            File.WriteAllBytes(SavePath, data);
    }

    // โหลดรูปที่เคยเลือกไว้ตอนเปิดเกม
    private void LoadSavedImage()
    {
        if (!saveToDisk || !File.Exists(SavePath)) return;
        ApplyImage(File.ReadAllBytes(SavePath));
    }

    // แปลง byte -> Texture -> ครอบเป็นจัตุรัส -> Sprite -> ใส่ทุก target
    private void ApplyImage(byte[] data)
    {
        Texture2D texture = new Texture2D(2, 2);
        if (!texture.LoadImage(data))
        {
            Debug.LogWarning("อ่านรูปไม่สำเร็จ (รองรับ .png / .jpg เท่านั้น)");
            return;
        }

        Texture2D square = CropToSquare(texture);
        Sprite sprite = Sprite.Create(
            square,
            new Rect(0, 0, square.width, square.height),
            new Vector2(0.5f, 0.5f)
        );

        foreach (Image img in targetImages)
        {
            if (img == null) continue;
            img.sprite = sprite;
            img.color = Color.white;   // กันกรณีสีถูกตั้งไว้จางๆ
            img.enabled = true;
        }
    }

    // ตัดรูปจากตรงกลางให้เป็นจัตุรัส -> ใส่ในวงกลมแล้วไม่ยืดเบี้ยว
    private Texture2D CropToSquare(Texture2D src)
    {
        int size = Mathf.Min(src.width, src.height);
        int x = (src.width - size) / 2;
        int y = (src.height - size) / 2;

        Texture2D result = new Texture2D(size, size, TextureFormat.RGBA32, false);
        result.SetPixels(src.GetPixels(x, y, size, size));
        result.Apply();
        return result;
    }
}
