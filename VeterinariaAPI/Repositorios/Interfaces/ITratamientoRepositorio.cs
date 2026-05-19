using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface ITratamientoRepositorio
{
    Task<IEnumerable<Tratamiento>> ObtenerTodosAsync();
    Task<Tratamiento?> ObtenerPorIdAsync(int id);
    Task<Tratamiento> CrearAsync(Tratamiento tratamiento);
    Task<Tratamiento?> ActualizarAsync(int id, Tratamiento tratamiento);
    Task<bool> EliminarAsync(int id);
}
