using System;
using System.ComponentModel.DataAnnotations;

namespace KSyncIT.Models
{
    public class ProjectFile
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; } = "";
        public string FilePath { get; set; } = "";
        public string FileType { get; set; } = ""; // .pdf, .zip и т.д.
        public DateTime UploadDate { get; set; } = DateTime.Now;

        public int ResidentId { get; set; }
        public virtual Resident? Resident { get; set; }
    }
}