namespace Albumm.Models
{
    public class ErrorViewModel
    {
        // รหัส ID ของ Request ที่เกิดปัญหา
        public string? RequestId { get; set; }

        // ตรวจสอบว่ามี RequestId หรือไม่เพื่อใช้แสดงผลในหน้าเว็บ
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}