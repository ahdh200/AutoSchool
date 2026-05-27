using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSchool.Models;

public class Car
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PlateNumber { get; set; } = string.Empty;

    public int Year { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = "Доступен"; // Доступен, На ТО, Неисправен

    public int? InstructorId { get; set; }

    [ForeignKey("InstructorId")]
    public virtual Instructor? Instructor { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
