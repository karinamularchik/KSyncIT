using System.ComponentModel.DataAnnotations;

namespace KSyncIT.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Role { get; set; } // Manager, Teacher, Parent
        public string? TempCode { get; set; } // ДОБАВИЛИ ЭТО ПОЛЕ
        public int? TeacherId { get; set; }
        public int? ResidentId { get; set; }
    }
}