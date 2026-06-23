using AuthApi.Models.Entities;

namespace AuthApi.Repositories.Interfaces;

public interface IUsuarioRolRepository
{
    void Agregar(UsuarioRol usuarioRol);
    List<UsuarioRol> ObtenerPorUsuario(int usuarioId);
}