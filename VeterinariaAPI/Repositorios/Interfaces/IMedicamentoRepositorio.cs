using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Repositorios.Interfaces;

public interface IMedicamentoRepositorio
{
    Task<IEnumerable<Medicamento>> ObtenerTodosAsync();
    Task<Medicamento?> ObtenerPorIdAsync(int id);
    Task<Medicamento> CrearAsync(Medicamento medicamento);
    Task<Medicamento?> ActualizarAsync(int id, Medicamento medicamento);
    Task<bool> EliminarAsync(int id);
}
