using AuthApi.Models.Entities;

namespace AuthApi.Repositories.Interfaces;

public interface IRolRepository
{
    Rol? ObtenerPorNombre(string nombre);
    List<Rol> ObtenerTodos();
}