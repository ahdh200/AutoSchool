using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSchool.Models;

public class Attendance
{
    [Key]
    public int Id { get; set; }

    public int StudentId { get; set; }

    [ForeignKey("StudentId")]
    public virtual Student Student { get; set; } = null!;

    public int ScheduleId { get; set; }

    [ForeignKey("ScheduleId")]
    public virtual Schedule Schedule { get; set; } = null!;

    public bool IsPresent { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }
}
