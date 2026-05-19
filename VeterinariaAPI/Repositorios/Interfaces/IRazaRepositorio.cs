using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface IRazaRepositorio
{
    Task<IEnumerable<Raza>> ObtenerTodosAsync();
    Task<Raza?> ObtenerPorNombreAsync(string nombre);
    Task<bool> ExisteAsync(string nombre);
    Task<Raza> CrearAsync(Raza raza);
    Task<Raza?> ActualizarAsync(string nombre, Raza raza);
    Task<bool> EliminarAsync(string nombre);
}
