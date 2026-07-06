using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSyncIT.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }
        public int LessonId { get; set; }
        public virtual Lesson? Lesson { get; set; }

        public int? ResidentId { get; set; }
        [ForeignKey("ResidentId")]
        public virtual Resident? Resident { get; set; }

        public int? TrialClientId { get; set; }
        [ForeignKey("TrialClientId")]
        public virtual TrialClient? TrialClient { get; set; }

        public bool IsPresent { get; set; }
        public decimal PriceAtMoment { get; set; }
        public string? Note { get; set; }
    }
}
