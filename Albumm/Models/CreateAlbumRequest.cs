using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Collections.Generic;

namespace Albumm.Models
{
    public class RequestCreateAlbum
    {
        [ValidateNever]
        public Album Album { get; set; } = new Album();

        public IFormFile? File { get; set; }

        public List<string>? SongNames { get; set; }

        public List<SongEditRequest>? Songs { get; set; }
    }

    public class SongEditRequest //ตอนที่อยู่ใน edit ใช้ id นำเพลงที่จะลบ
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}