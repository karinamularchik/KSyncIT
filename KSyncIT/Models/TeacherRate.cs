using System.ComponentModel.DataAnnotations;

namespace KSyncIT.Models
{
    public class TeacherRate
    {
        [Key]
        public int Id { get; set; }

        public int TeacherId { get; set; }
        public virtual Teacher? Teacher { get; set; }

        public string? Name { get; set; } // Например: "Групповой стандарт"

        // Добавляем это поле обратно, чтобы View не ругалась
        public string? LessonType { get; set; } // Групповой, Отработка, Пробник

        public int DurationMinutes { get; set; } // 60, 120
        public decimal Amount { get; set; } // Сумма (18, 20, 36, 40)

        public int? MinResidents { get; set; } // Порог учеников (например, 7)
    }
}