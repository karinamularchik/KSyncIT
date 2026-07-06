using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KSyncIT.Models
{
    public class Resident
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        public string? FullName { get; set; }

        public DateTime? BirthDate { get; set; }
        public int Age { get; set; }
        public string? Gender { get; set; }
        public string? PersonType { get; set; } = "Физическое лицо";

        public string? Phone { get; set; }
        public string? ParentName { get; set; }
        public string? Address { get; set; }
        public string? Location { get; set; }

        public string? ContractNumber { get; set; }
        public DateTime? StartDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Активен";
        public string? AcademicYear { get; set; } = "2026-2027";

        // Поля для договора (Паспорт)
        public string? PassportSeries { get; set; }
        public string? PassportIssuedBy { get; set; }
        public DateTime? PassportIssuedDate { get; set; }
        public string? RegistrationAddress { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Balance { get; set; }

        // СВЯЗЬ С ГРУППОЙ (Пишем только ОДИН раз)
        public int? StudyGroupId { get; set; }

        [ForeignKey("StudyGroupId")]
        public virtual StudyGroup? StudyGroup { get; set; }

        // Коллекции
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<ResidentComment> ResidentComments { get; set; } = new List<ResidentComment>();
        // Добавь это в класс Resident
        public virtual ICollection<ProjectFile> ProjectFiles { get; set; } = new List<ProjectFile>();
    }
}