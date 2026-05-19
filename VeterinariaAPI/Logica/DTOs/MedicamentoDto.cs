using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record MedicamentoResponseDto(int Id, string Nombre, string Tipo, string Dosis);

public record MedicamentoCreateDto(string Nombre, string Tipo, string Dosis);

public record MedicamentoUpdateDto(string Nombre, string Tipo, string Dosis);

public static class MedicamentoMapper
{
    public static MedicamentoResponseDto ToDto(Medicamento m) =>
        new(m.Id, m.Nombre, m.Tipo, m.Dosis);

    public static Medicamento ToEntity(MedicamentoCreateDto dto) => new()
    {
        Nombre = dto.Nombre,
        Tipo = dto.Tipo,
        Dosis = dto.Dosis
    };
}
