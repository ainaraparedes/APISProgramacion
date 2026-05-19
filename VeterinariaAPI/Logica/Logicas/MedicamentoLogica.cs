using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class MedicamentoLogica
{
    private readonly IMedicamentoRepositorio _repo;

    public MedicamentoLogica(IMedicamentoRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<MedicamentoResponseDto>> ObtenerTodosAsync() =>
        (await _repo.ObtenerTodosAsync()).Select(MedicamentoMapper.ToDto);

    public async Task<MedicamentoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var m = await _repo.ObtenerPorIdAsync(id);
        return m is null ? null : MedicamentoMapper.ToDto(m);
    }

    public async Task<(MedicamentoResponseDto? resultado, string? error, int statusCode)> CrearAsync(MedicamentoCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return (null, "El nombre del medicamento es obligatorio.", 422);

        var m = await _repo.CrearAsync(MedicamentoMapper.ToEntity(dto));
        return (MedicamentoMapper.ToDto(m), null, 201);
    }

    public async Task<(MedicamentoResponseDto? resultado, string? error)> ActualizarAsync(int id, MedicamentoUpdateDto dto)
    {
        var entidad = new Entidades.Medicamento { Nombre = dto.Nombre, Tipo = dto.Tipo, Dosis = dto.Dosis };
        var actualizado = await _repo.ActualizarAsync(id, entidad);
        if (actualizado is null) return (null, $"Medicamento con id {id} no encontrado.");

        return (MedicamentoMapper.ToDto(actualizado), null);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(int id)
    {
        var eliminado = await _repo.EliminarAsync(id);
        return eliminado ? (true, null) : (false, $"Medicamento con id {id} no encontrado.");
    }
}
