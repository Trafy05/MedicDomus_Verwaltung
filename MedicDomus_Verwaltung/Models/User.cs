namespace MedicDomus_Verwaltung.Models;

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
}

public enum RoleType
{
    Admin,
    Arzt,
    Mitarbeiter
}