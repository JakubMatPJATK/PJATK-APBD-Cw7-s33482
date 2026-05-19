using System.ComponentModel.DataAnnotations;

namespace Zad7_EF_Core.Models;

public class PC
{
    public int Id { get; set; }
    
    [MaxLength(50)]
    public string Name { get; set; }
    
    public float Weight { get; set; }
    
    public int Warranty { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public int Stock { get; set; }
    
    public ICollection<PCComponent> PCComponents { get; set; }
}