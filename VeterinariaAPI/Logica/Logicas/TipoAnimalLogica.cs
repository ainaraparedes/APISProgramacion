using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class TipoAnimalLogica
{
    private readonly ITipoAnimalRepositorio _repo;

    public TipoAnimalLogica(ITipoAnimalRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<TipoAnimalResponseDto>> ObtenerTodosAsync() =>
        (await _repo.ObtenerTodosAsync()).Select(TipoAnimalMapper.ToDto);

    public async Task<TipoAnimalResponseDto?> ObtenerPorIdAsync(int id)
    {
        var t = await _repo.ObtenerPorIdAsync(id);
        return t is null ? null : TipoAnimalMapper.ToDto(t);
    }

    public async Task<(TipoAnimalResponseDto? resultado, string? error, int statusCode)> CrearAsync(TipoAnimalCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return (null, "El nombre del tipo de animal es obligatorio.", 422);

        var t = await _repo.CrearAsync(TipoAnimalMapper.ToEntity(dto));
        return (TipoAnimalMapper.ToDto(t), null, 201);
    }

    public async Task<(TipoAnimalResponseDto? resultado, string? error)> ActualizarAsync(int id, TipoAnimalUpdateDto dto)
    {
        var entidad = new Entidades.TipoAnimal { Nombre = dto.Nombre, TipoEspecie = dto.TipoEspecie };
        var actualizado = await _repo.ActualizarAsync(id, entidad);
        if (actualizado is null) return (null, $"TipoAnimal con id {id} no encontrado.");

        return (TipoAnimalMapper.ToDto(actualizado), null);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(int id)
    {
        var eliminado = await _repo.EliminarAsync(id);
        return eliminado ? (true, null) : (false, $"TipoAnimal con id {id} no encontrado.");
    }
}
