using System.ComponentModel.DataAnnotations;

namespace MedicDomus_Verwaltung.Models.Dtos;

public class ArztDto
{
    [MaxLength(100)] 
    public string ArztName { get; set; } = "";
    public decimal ArztFaktor { get; set; }
}