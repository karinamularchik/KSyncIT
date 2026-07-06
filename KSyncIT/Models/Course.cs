using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSyncIT.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        // ВОТ ЭТОГО ПОЛЯ НЕ ХВАТАЛО:
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }
    }
}