using System;
using System.Collections.Generic;

namespace Albumm.Domain.Entities
{
    public partial class Album
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? FileId { get; set; }
        public virtual File? File { get; set; }
        public string? Description { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public byte IsDelete { get; set; }

        public List<Song> Songs { get; set; } = new List<Song>();
    }
}