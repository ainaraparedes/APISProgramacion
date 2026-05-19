using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record DuenoResponseDto(string Dni, string Nombre, string Apellido);

public record DuenoCreateDto(string Dni, string Nombre, string Apellido);

public record DuenoUpdateDto(string Nombre, string Apellido);

public static class DuenoMapper
{
    public static DuenoResponseDto ToDto(Dueno d) => new(d.Dni, d.Nombre, d.Apellido);

    public static Dueno ToEntity(DuenoCreateDto dto) => new()
    {
        Dni = dto.Dni,
        Nombre = dto.Nombre,
        Apellido = dto.Apellido
    };
}
