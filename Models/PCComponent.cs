using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zad7_EF_Core.Models;

public class PCComponent
{
    public int PCId { get; set; }
    
    [MaxLength(10)]
    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; }
    
    public int Amount { get; set; }
    
    public PC Pc { get; set; }
    public Component Component { get; set; }
}