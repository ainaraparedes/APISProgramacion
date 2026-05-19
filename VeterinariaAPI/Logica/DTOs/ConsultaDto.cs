using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record ConsultaResponseDto(
    int Id,
    int AnimalId,
    DateTime Fecha,
    string Motivo,
    string Tratamiento,
    string Medicamentos
);

public record ConsultaListDto(
    int Id,
    DateTime Fecha,
    string Motivo,
    string Tratamiento,
    string Medicamentos
);

public record ConsultaCreateDto(
    DateTime Fecha,
    string Motivo,
    string Tratamiento,
    string Medicamentos
);

public record ConsultaUpdateDto(
    DateTime Fecha,
    string Motivo,
    string Tratamiento,
    string Medicamentos
);

public static class ConsultaMapper
{
    public static ConsultaResponseDto ToDto(Consulta c) =>
        new(c.Id, c.AnimalId, c.Fecha, c.Motivo, c.Tratamiento, c.Medicamentos);

    public static ConsultaListDto ToListDto(Consulta c) =>
        new(c.Id, c.Fecha, c.Motivo, c.Tratamiento, c.Medicamentos);

    public static Consulta ToEntity(ConsultaCreateDto dto, int animalId) => new()
    {
        AnimalId = animalId,
        Fecha = dto.Fecha,
        Motivo = dto.Motivo,
        Tratamiento = dto.Tratamiento,
        Medicamentos = dto.Medicamentos
    };
}
