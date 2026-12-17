using System.ComponentModel.DataAnnotations;

namespace MedicDomus_Verwaltung.Models.Dtos;

public class LeistungDto
{
    [MaxLength(100)] 
    public string Bezeichnung { get; set; } = "";
    public bool Abrechenbar { get; set; }
}