using System.ComponentModel.DataAnnotations;

namespace MedicDomus_Verwaltung.Models;

public sealed class Patient
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Vorname { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Straße { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string Hausnummer { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string PLZ { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Ort { get; set; } = string.Empty;
}
