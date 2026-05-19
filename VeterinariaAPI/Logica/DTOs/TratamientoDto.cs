using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record TratamientoResponseDto(
    int Id,
    int AnimalId,
    string Nombre,
    DateTime Fecha,
    string Observacion,
    string Indicaciones,
    string Medicamentos
);

public record TratamientoCreateDto(
    int AnimalId,
    string Nombre,
    DateTime Fecha,
    string Observacion,
    string Indicaciones,
    string Medicamentos
);

public record TratamientoUpdateDto(
    int AnimalId,
    string Nombre,
    DateTime Fecha,
    string Observacion,
    string Indicaciones,
    string Medicamentos
);

public static class TratamientoMapper
{
    public static TratamientoResponseDto ToDto(Tratamiento t) =>
        new(t.Id, t.AnimalId, t.Nombre, t.Fecha, t.Observacion, t.Indicaciones, t.Medicamentos);

    public static Tratamiento ToEntity(TratamientoCreateDto dto) => new()
    {
        AnimalId = dto.AnimalId,
        Nombre = dto.Nombre,
        Fecha = dto.Fecha,
        Observacion = dto.Observacion,
        Indicaciones = dto.Indicaciones,
        Medicamentos = dto.Medicamentos
    };
}
