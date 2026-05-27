using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSchool.Models;

public class Grade
{
    [Key]
    public int Id { get; set; }

    public int StudentId { get; set; }

    [ForeignKey("StudentId")]
    public virtual Student Student { get; set; } = null!;

    [StringLength(50)]
    public string Type { get; set; } = "Теория"; // Теория, Практика, Экзамен

    [StringLength(20)]
    public string Value { get; set; } = string.Empty; // 5, 4, 3, 2, Зачтено, Не зачтено

    public DateTime Date { get; set; } = DateTime.Now;

    [StringLength(500)]
    public string? Comment { get; set; }
}
