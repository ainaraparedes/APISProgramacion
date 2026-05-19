using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface IConsultaRepositorio
{
    Task<IEnumerable<Consulta>> ObtenerPorAnimalAsync(int animalId);
    Task<Consulta?> ObtenerPorIdAsync(int id);
    Task<Consulta> CrearAsync(Consulta consulta);
    Task<Consulta?> ActualizarAsync(int id, Consulta consulta);
    Task<bool> EliminarAsync(int id);
}
