using System.ComponentModel.DataAnnotations;

namespace AutoSchool.Models;

public class Instructor
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? LicenseNumber { get; set; }

    [StringLength(200)]
    public string? Specialization { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = "Активен"; // Активен, В отпуске, Уволен

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
