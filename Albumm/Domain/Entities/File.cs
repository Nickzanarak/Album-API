using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Albumm.Domain.Entities
{
    [Table("File")] 
    public partial class File
    {
        [Key]
        public string Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }

        public bool IsDelete { get; set; }
    }
}