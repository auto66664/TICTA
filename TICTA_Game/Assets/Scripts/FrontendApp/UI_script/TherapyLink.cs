using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

// ปุ่ม "เริ่มการบำบัด" ในหน้า manual_Page — พาออกจากเกมไปหน้าเซสชันของเว็บ AI-Rehab
// (เว็บอ่านท่าทางด้วยกล้อง + โค้ชเสียงไทย คนละโปรเจกต์กับ ticta-deploy)
//
// ญาติกับ DoctorPortalLink.cs — ต่างกันแค่ปลายทาง ที่แยกสคริปต์เพราะปลายทางของ
// เว็บบำบัด "ยังไม่แน่ว่าจะอยู่โดเมนเดียวกันไหม" ต่างจากเว็บหมอที่ same-origin แน่นอน
//
// ─── ตั้งช่อง Destination ยังไง ────────────────────────────────────────────
//
// ขึ้นกับว่าเอา AI-Rehab ไป deploy ที่ไหน มีสองแบบ ใส่ได้ทั้งคู่ในช่องเดียวกัน
//
//   1. เป็น service ที่ 3 ในโดเมนของงาน (ต้องขอ path เพิ่ม — คู่มือข้อ 13)
//        Destination = /rehab/mode/session
//      เว้น host ไว้ให้เบราว์เซอร์เติม origin เอง same-origin เลยไม่ต้องแตะ CORS
//      และไม่ต้อง build เกมใหม่ตอนย้ายโดเมน เหตุผลเดียวกับ ApiConfig.cs
//
//   2. แยกไปโฮสต์ที่อื่น (Vercel ฯลฯ) — ใส่ URL เต็ม
//        Destination = https://ai-rehab.vercel.app/mode/session
//      กรณีนี้ช่อง Editor Base Url ไม่ถูกใช้เลย
//
// ─── ทำไมไม่ใช้ Application.OpenURL ───────────────────────────────────────
//
// บน WebGL มันถูกแปลเป็น window.open() ซึ่งโดน popup blocker กินบ่อย เพราะ Unity
// ประมวลผลคลิกช้ากว่า event จริงของเบราว์เซอร์อยู่หนึ่งเฟรม เบราว์เซอร์เลยไม่นับ
// ว่าเป็น user gesture — เปลี่ยน location ของแท็บเดิมไม่มีข้อจำกัดนี้
// (ดู Assets/Plugins/WebGL/SiteNavigation.jslib)

[RequireComponent(typeof(Button))]
public class TherapyLink : MonoBehaviour
{
    [Header("ปลายทาง")]
    [Tooltip("path ล้วน (/rehab/mode/session) = โดเมนเดียวกับเกม | " +
             "หรือ URL เต็ม (https://...) = โฮสต์แยก")]
    [SerializeField] private string destination = "/mode/session";

    [Tooltip("ใช้เฉพาะตอนรันใน Editor/PC และเฉพาะเมื่อ Destination เป็น path ล้วน\n" +
             "dev: อย่าใช้ 3000 เด็ดขาด — พอร์ตนั้นเป็นของ service api\n" +
             "รัน AI-Rehab ด้วย  npm run dev -- -p 3002")]
    [SerializeField] private string editorBaseUrl = "http://localhost:3002";

    [Header("ส่งตัวตนผู้ป่วยไปด้วย")]
    [Tooltip("ต่อ ?patient=<uuid> ท้าย URL\n" +
             "ตอนนี้เว็บ AI-Rehab ยังไม่ได้อ่านค่านี้ (ยังไม่มีระบบ auth) เปิดไว้เฉย ๆ " +
             "ไม่ทำให้พัง แต่ก็ยังไม่มีผลอะไรจนกว่าฝั่งเว็บจะรับค่า")]
    [SerializeField] private bool sendPatientId = false;

#if UNITY_WEBGL && !UNITY_EDITOR
    // นิยามอยู่ใน Assets/Plugins/WebGL/SiteNavigation.jslib — ตัวเดียวกับที่
    // DoctorPortalLink ใช้ ประกาศซ้ำได้ ผูกกับ symbol เดียวกัน
    [DllImport("__Internal")]
    private static extern void TictaOpenSiteUrl(string url);
#endif

    // ผูก listener เองตั้งแต่ Awake แบบเดียวกับ DoctorPortalLink
    // ห้ามไปเพิ่มใน On Click () ของปุ่มใน Inspector อีก — ใส่ซ้ำจะยิงสองครั้ง
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Open);
    }

    public void Open()
    {
        string url = Resolve();

        if (sendPatientId && UserSession.IsLoggedIn)
            url += (url.Contains("?") ? "&" : "?")
                 + "patient=" + UnityWebRequest.EscapeURL(UserSession.UserId);

        if (string.IsNullOrEmpty(url))
        {
            Debug.LogWarning("[TherapyLink] ช่อง Destination ว่าง — ไม่รู้จะพาไปไหน");
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        TictaOpenSiteUrl(url);
#else
        Application.OpenURL(url);   // Editor/PC: เปิดเบราว์เซอร์ของเครื่อง
#endif
    }

    private string Resolve()
    {
        string dest = (destination ?? "").Trim();
        if (dest.Length == 0) return "";

        // URL เต็มใช้ได้ตรง ๆ ทั้งสองสภาพแวดล้อม ไม่ต้องเติมอะไร
        if (dest.StartsWith("http://") || dest.StartsWith("https://")) return dest;

        if (!dest.StartsWith("/")) dest = "/" + dest;

#if UNITY_WEBGL && !UNITY_EDITOR
        return dest;   // เบราว์เซอร์เติม origin ให้เอง
#else
        return (editorBaseUrl ?? "").TrimEnd('/') + dest;
#endif
    }
}
