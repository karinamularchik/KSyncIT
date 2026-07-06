using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSyncIT.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }

        public DateTime StartTime { get; set; }

        public string? BranchName { get; set; }

        public string? LessonType { get; set; } // Групповой, Отработка, Пробник

        // Связь с группой
        public int? StudyGroupId { get; set; }
        [ForeignKey("StudyGroupId")]
        public virtual StudyGroup? StudyGroup { get; set; }

        // Связь с конкретным учеником (для отработок)
        public int? ResidentId { get; set; }
        [ForeignKey("ResidentId")]
        public virtual Resident? Resident { get; set; }

        // Связь с конкретным учителем (кто ведет этот урок)
        public int? TeacherId { get; set; }
        [ForeignKey("TeacherId")]
        public virtual Teacher? Teacher { get; set; }
    }
}