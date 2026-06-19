using AuthApi.Models.Entities;

namespace AuthApi.Repositories.Interfaces;

public interface ITokenBlacklistRepository
{
    void Agregar(TokenBlacklist token);
    bool EstaEnBlacklist(string token);
    void EliminarExpirados();
}