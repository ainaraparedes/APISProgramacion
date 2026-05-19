using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class TratamientoLogica
{
    private readonly ITratamientoRepositorio _tratamientoRepo;
    private readonly IAnimalRepositorio _animalRepo;

    public TratamientoLogica(ITratamientoRepositorio tratamientoRepo, IAnimalRepositorio animalRepo)
    {
        _tratamientoRepo = tratamientoRepo;
        _animalRepo = animalRepo;
    }

    public async Task<IEnumerable<TratamientoResponseDto>> ObtenerTodosAsync() =>
        (await _tratamientoRepo.ObtenerTodosAsync()).Select(TratamientoMapper.ToDto);

    public async Task<TratamientoResponseDto?> ObtenerPorIdAsync(int id)
    {
        var t = await _tratamientoRepo.ObtenerPorIdAsync(id);
        return t is null ? null : TratamientoMapper.ToDto(t);
    }

    public async Task<(TratamientoResponseDto? resultado, string? error, int statusCode)> CrearAsync(TratamientoCreateDto dto)
    {
        var animal = await _animalRepo.ObtenerPorIdAsync(dto.AnimalId);
        if (animal is null) return (null, $"Animal con id {dto.AnimalId} no encontrado.", 404);

        if (dto.Fecha == default) return (null, "La fecha del tratamiento es inválida.", 422);

        var t = await _tratamientoRepo.CrearAsync(TratamientoMapper.ToEntity(dto));
        return (TratamientoMapper.ToDto(t), null, 201);
    }

    public async Task<(TratamientoResponseDto? resultado, string? error, int statusCode)> ActualizarAsync(int id, TratamientoUpdateDto dto)
    {
        var animal = await _animalRepo.ObtenerPorIdAsync(dto.AnimalId);
        if (animal is null) return (null, $"Animal con id {dto.AnimalId} no encontrado.", 404);

        if (dto.Fecha == default) return (null, "La fecha del tratamiento es inválida.", 422);

        var entidad = new Entidades.Tratamiento
        {
            AnimalId = dto.AnimalId,
            Nombre = dto.Nombre,
            Fecha = dto.Fecha,
            Observacion = dto.Observacion,
            Indicaciones = dto.Indicaciones,
            Medicamentos = dto.Medicamentos
        };

        var actualizado = await _tratamientoRepo.ActualizarAsync(id, entidad);
        if (actualizado is null) return (null, $"Tratamiento con id {id} no encontrado.", 404);

        return (TratamientoMapper.ToDto(actualizado), null, 200);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(int id)
    {
        var eliminado = await _tratamientoRepo.EliminarAsync(id);
        return eliminado ? (true, null) : (false, $"Tratamiento con id {id} no encontrado.");
    }
}
