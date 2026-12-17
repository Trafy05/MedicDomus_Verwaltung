namespace MedicDomus_Verwaltung.Models.Dtos;

public class BehandlungDto
{
    public int PatientenNr { get; set; }
    public int LeistungsNr { get; set; }
    public DateOnly Datum { get; set; }
    public decimal Preis { get; set; }
}