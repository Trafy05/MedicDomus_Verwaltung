using System.ComponentModel.DataAnnotations;

namespace MedicDomus_Verwaltung.Models.Dtos;

public class PatientDto
{
    public int ArztNr { get; set; }
    [MaxLength(100)]
    public string Nachname { get; set; } = "";
    [MaxLength(100)]
    public string Vorname { get; set; } = "";
    [MaxLength(100)]
    public string Adresse { get; set; } = "";
    [MaxLength(10)]
    public string HausNr { get; set; } = "";
    [MaxLength(10)]
    public string Postleitzahl { get; set; } = "";
    [MaxLength(100)]
    public string Ort { get; set; } = "";
}