using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace KSyncIT.Models
{
    public class TrialClient
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО ребёнка обязательно")]
        public string? ChildFullName { get; set; }

        [Required(ErrorMessage = "Имя родителя обязательно")]
        public string? ParentName { get; set; }

        [Required(ErrorMessage = "Телефон родителя обязателен")]
        public string? ParentPhone { get; set; }

        public int LessonId { get; set; }
        [ForeignKey("LessonId")]
        public virtual Lesson? Lesson { get; set; }

        // Статус лида: New, Converted, Ignored
        public string Status { get; set; } = "New";

        // После конвертации — привязка к карточке клиента
        public int? ResidentId { get; set; }
        [ForeignKey("ResidentId")]
        public virtual Resident? Resident { get; set; }

        // Отзывы/комментарии тьютора и менеджера
        public virtual ICollection<ResidentComment> Comments { get; set; } = new List<ResidentComment>();
    }
}
