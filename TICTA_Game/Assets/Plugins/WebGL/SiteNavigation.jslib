// พาเบราว์เซอร์ออกจากหน้าเกมไปหน้าอื่นในโดเมนเดียวกัน — ใช้โดย DoctorPortalLink.cs
//
// ทำไมไม่ใช้ Application.OpenURL: บน WebGL มันถูกแปลเป็น window.open() ซึ่ง
//   1. เปิดแท็บใหม่ ทั้งที่เคสนี้เราอยากออกจากเกมไปเลย
//   2. โดน popup blocker กินบ่อย เพราะ Unity ประมวลผลคลิกไม่ทันในเฟรมเดียวกับ
//      event ของเบราว์เซอร์ พอเรียก window.open ทีหลังเบราว์เซอร์เลยไม่นับว่า
//      เป็น user gesture
//
// เปลี่ยน location ของแท็บเดิมไม่มีข้อจำกัดพวกนี้
//
// url ที่รับเข้ามาเป็น path ล้วน ("/login") เบราว์เซอร์เติม origin ให้เอง
// จึงใช้ได้ทั้ง localhost และ https://teamNN.aiforthai.in.th โดยไม่ต้อง build ใหม่

mergeInto(LibraryManager.library, {
  TictaOpenSiteUrl: function (urlPtr) {
    window.location.href = UTF8ToString(urlPtr);
  },
});
