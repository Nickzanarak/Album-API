using System;
namespace Albumm.Models
{
    public partial class Song // เติม partial เพื่อให้สามารถแยกไฟล์เขียน Logic เพิ่มเติมได้ในอนาคต
    {
        public int Id { get; set; }
        public int AlbumId { get; set; }
        public string Name { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public byte IsDelete { get; set; }
    }
}