using System.ComponentModel.DataAnnotations;

namespace Zad7_EF_Core.DTOs;

public class PcRequestDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}