using System.ComponentModel.DataAnnotations;

namespace MedicDomus_Verwaltung.Models;

public class Arzt
{
    public required int ArztNr { get; set; }
    [MaxLength(100)] 
    public string ArztName { get; set; } = "";
    public decimal ArztFaktor { get; set; }
}