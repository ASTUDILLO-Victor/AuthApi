using AuthApi.Models.Entities;

namespace AuthApi.Repositories.Interfaces;

public interface IRefreshTokenRepository
{
    RefreshToken Agregar(RefreshToken refreshToken);
    RefreshToken? ObtenerPorToken(string token);
    void Revocar(RefreshToken refreshToken);
    void EliminarExpirados();
}