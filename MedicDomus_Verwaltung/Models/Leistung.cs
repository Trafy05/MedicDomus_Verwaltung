using System.ComponentModel.DataAnnotations;

namespace MedicDomus_Verwaltung.Models;

public class Leistung
{
    public required int LeistungsNr { get; set; }
    [MaxLength(100)] 
    public string Bezeichnung { get; set; } = "";
    public bool Abrechenbar { get; set; }
}