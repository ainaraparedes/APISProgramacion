using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface ITipoAnimalRepositorio
{
    Task<IEnumerable<TipoAnimal>> ObtenerTodosAsync();
    Task<TipoAnimal?> ObtenerPorIdAsync(int id);
    Task<TipoAnimal> CrearAsync(TipoAnimal tipoAnimal);
    Task<TipoAnimal?> ActualizarAsync(int id, TipoAnimal tipoAnimal);
    Task<bool> EliminarAsync(int id);
}
