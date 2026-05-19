using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zad7_EF_Core.Models;

public class Component
{
    [Key]
    [MaxLength(10)]
    [Column(TypeName = "char(10)")]
    public string Code { get; set; }
    
    [MaxLength(300)]
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId { get; set; }

    public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
    
   
    [ForeignKey("ComponentManufacturersId")]
    public ComponentManufacturer ComponentManufacturer { get; set; }
    
    [ForeignKey("ComponentTypesId")]
    public ComponentType ComponentType { get; set; }
}