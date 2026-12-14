namespace MedicDomus_Verwaltung.Models;

public class Behandlung
{
    public required int BehandlungsNr { get; set; }
    public int PatientenNr { get; set; }
    public int LeistungsNr { get; set; }
    public DateOnly Datum { get; set; }
    public decimal Preis { get; set; }
}