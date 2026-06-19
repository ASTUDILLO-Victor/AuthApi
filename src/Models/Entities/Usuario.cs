namespace AuthApi.Models.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Rol { get; set; } = "Cliente";
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    public DateTime? UltimoLogin { get; set; }
    public List<RefreshToken> RefreshTokens { get; set; } = new();
}