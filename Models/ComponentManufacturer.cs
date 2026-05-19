using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zad7_EF_Core.Models;

public class ComponentManufacturer
{
    public int Id { get; set; }
    
    [MaxLength(30)]
    public string Abbreviation { get; set; }
    
    [MaxLength(300)]
    public string FullName { get; set; }
    
    public DateOnly FoundationDate { get; set; }
    
    public ICollection<Component> Components { get; set; } = new List<Component>();
}