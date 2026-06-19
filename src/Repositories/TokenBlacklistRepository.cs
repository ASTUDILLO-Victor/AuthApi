using AuthApi.Data;
using AuthApi.Models.Entities;
using AuthApi.Repositories.Interfaces;

namespace AuthApi.Repositories;

public class TokenBlacklistRepository : ITokenBlacklistRepository
{
    private readonly AppDbContext _context;

    public TokenBlacklistRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Agregar(TokenBlacklist token)
    {
        _context.TokenBlacklist.Add(token);
        _context.SaveChanges();
    }

    public bool EstaEnBlacklist(string token)
    {
        return _context.TokenBlacklist.Any(t => t.Token == token);
    }

    public void EliminarExpirados()
    {
        var expirados = _context.TokenBlacklist
            .Where(t => t.FechaExpiracion < DateTime.Now)
            .ToList();
        _context.TokenBlacklist.RemoveRange(expirados);
        _context.SaveChanges();
    }
}