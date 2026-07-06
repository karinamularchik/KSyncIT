using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSyncIT.Models
{
    public class ResidentComment
    {
        [Key]
        public int Id { get; set; }

        public int? ResidentId { get; set; }
        [ForeignKey("ResidentId")]
        public virtual Resident? Resident { get; set; }

        public int? TrialClientId { get; set; }
        [ForeignKey("TrialClientId")]
        public virtual TrialClient? TrialClient { get; set; }

        public string Text { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public string? Author { get; set; } // Имя автора (ФИО педагога или email менеджера)
    }
}
