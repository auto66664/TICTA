// โครงสร้างข้อมูลที่ใช้แปลง JSON ไป-กลับกับ backend
// JsonUtility จับคู่ด้วย "ชื่อ field" ต้องตรงกับ key ใน JSON

[System.Serializable]
public class RegisterRequest
{
    public string name;
    public string email;
    public string password;
}

[System.Serializable]
public class LoginRequest
{
    public string email;
    public string password;
}

// ผลลัพธ์ที่ backend ส่งกลับเมื่อสำเร็จ: { id, name, email }
[System.Serializable]
public class AuthResponse
{
    public string id;
    public string name;
    public string email;
}

// ผลลัพธ์เมื่อผิดพลาด: { error: "..." }
[System.Serializable]
public class ErrorResponse
{
    public string error;
}
