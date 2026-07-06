using KSyncIT.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Transaction
{
    [Key]
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string? Description { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }
    public string? Type { get; set; } // Income / Expense

    // Новые поля
    public string? PaymentMethod { get; set; } // Карта, Наличные, ЕРИП
    public string? PayerName { get; set; }     // Кто оплатил (Родитель)
    public string? Location { get; set; }      // Локация платежа

    public int ResidentId { get; set; }
    public virtual Resident? Resident { get; set; }
}