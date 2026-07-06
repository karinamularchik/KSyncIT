using System.ComponentModel.DataAnnotations;

namespace KSyncIT.Models
{
    public class Teacher
    {
        [Key] public int Id { get; set; }
        [Required] public string? FullName { get; set; }
        public string? Email { get; set; }
        public DateTime BirthDate { get; set; } = new DateTime(1990, 1, 1);
        public string? Specialization { get; set; }
        public int WeeklyLoad { get; set; }
        public virtual ICollection<StudyGroup> StudyGroups { get; set; } = new List<StudyGroup>();
        public virtual ICollection<TeacherRate> TeacherRates { get; set; } = new List<TeacherRate>();
        public int Age => DateTime.Now.Year - BirthDate.Year;
    }
}