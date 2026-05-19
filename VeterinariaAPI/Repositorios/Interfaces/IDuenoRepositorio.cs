using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface IDuenoRepositorio
{
    Task<IEnumerable<Dueno>> ObtenerTodosAsync();
    Task<Dueno?> ObtenerPorDniAsync(string dni);
    Task<bool> ExisteAsync(string dni);
    Task<Dueno> CrearAsync(Dueno dueno);
    Task<Dueno?> ActualizarAsync(string dni, Dueno dueno);
    Task<bool> EliminarAsync(string dni);
}
