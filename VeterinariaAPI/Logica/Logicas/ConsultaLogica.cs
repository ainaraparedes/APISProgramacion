using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class ConsultaLogica
{
    private readonly IConsultaRepositorio _consultaRepo;
    private readonly IAnimalRepositorio _animalRepo;

    public ConsultaLogica(IConsultaRepositorio consultaRepo, IAnimalRepositorio animalRepo)
    {
        _consultaRepo = consultaRepo;
        _animalRepo = animalRepo;
    }

    public async Task<(IEnumerable<ConsultaListDto>? resultado, string? error)> ObtenerPorAnimalAsync(int animalId)
    {
        var animal = await _animalRepo.ObtenerPorIdAsync(animalId);
        if (animal is null) return (null, $"Animal con id {animalId} no encontrado.");

        var consultas = await _consultaRepo.ObtenerPorAnimalAsync(animalId);
        return (consultas.Select(ConsultaMapper.ToListDto), null);
    }

    public async Task<ConsultaResponseDto?> ObtenerPorIdAsync(int id)
    {
        var consulta = await _consultaRepo.ObtenerPorIdAsync(id);
        return consulta is null ? null : ConsultaMapper.ToDto(consulta);
    }

    public async Task<(ConsultaResponseDto? resultado, string? error, int statusCode)> CrearAsync(int animalId, ConsultaCreateDto dto)
    {
        var animal = await _animalRepo.ObtenerPorIdAsync(animalId);
        if (animal is null) return (null, $"Animal con id {animalId} no encontrado.", 404);

        if (dto.Fecha == default)
            return (null, "La fecha de la consulta es inválida.", 422);

        var consulta = await _consultaRepo.CrearAsync(ConsultaMapper.ToEntity(dto, animalId));
        return (ConsultaMapper.ToDto(consulta), null, 201);
    }

    public async Task<(ConsultaResponseDto? resultado, string? error, int statusCode)> ActualizarAsync(int id, ConsultaUpdateDto dto)
    {
        if (dto.Fecha == default)
            return (null, "La fecha de la consulta es inválida.", 422);

        var entidad = new Entidades.Consulta
        {
            Fecha = dto.Fecha,
            Motivo = dto.Motivo,
            Tratamiento = dto.Tratamiento,
            Medicamentos = dto.Medicamentos
        };

        var actualizado = await _consultaRepo.ActualizarAsync(id, entidad);
        if (actualizado is null) return (null, $"Consulta con id {id} no encontrada.", 404);

        return (ConsultaMapper.ToDto(actualizado), null, 200);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(int id)
    {
        var eliminado = await _consultaRepo.EliminarAsync(id);
        return eliminado ? (true, null) : (false, $"Consulta con id {id} no encontrada.");
    }
}
