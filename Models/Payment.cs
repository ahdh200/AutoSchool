using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSchool.Models;

public class Payment
{
    [Key]
    public int Id { get; set; }

    public int StudentId { get; set; }

    [ForeignKey("StudentId")]
    public virtual Student Student { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.Now;

    [StringLength(50)]
    public string Type { get; set; } = "Наличные"; // Наличные, Карта, Рассрочка

    [StringLength(50)]
    public string Status { get; set; } = "Оплачено"; // Оплачено, Не оплачено, Частично

    [StringLength(500)]
    public string? Comment { get; set; }
}
