using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface IAnimalRepositorio
{
    Task<IEnumerable<Animal>> ObtenerTodosAsync();
    Task<Animal?> ObtenerPorIdAsync(int id);
    Task<Animal> CrearAsync(Animal animal);
    Task<Animal?> ActualizarAsync(int id, Animal animal);
    Task<bool> EliminarAsync(int id);
}
