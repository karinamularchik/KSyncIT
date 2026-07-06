using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSyncIT.Models
{
    public class StudyGroup
    {
        [Key] public int Id { get; set; }
        [Required] public string? Name { get; set; }
        public int MaxCapacity { get; set; }

        // Связь с курсом
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        // Связь с педагогом
        public int TeacherId { get; set; }
        [ForeignKey("TeacherId")]
        public virtual Teacher? Teacher { get; set; }

        // Расписание группы: дни недели через запятую (например "Пн,Чт")
        public string? ScheduleDays { get; set; }

        // Время начала занятий
        public TimeSpan? ScheduleTime { get; set; }

        // Локация (филиал)
        public string? BranchName { get; set; }

        // Навигационные свойства для доступа к студентам и урокам
        public virtual ICollection<Resident> Residents { get; set; } = new List<Resident>();
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}