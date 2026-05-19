using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record RazaResponseDto(string Nombre, string Pelaje, string PesoPromedio, string Contextura);

public record RazaCreateDto(string Nombre, string Pelaje, string PesoPromedio, string Contextura);

public record RazaUpdateDto(string Pelaje, string PesoPromedio, string Contextura);

public static class RazaMapper
{
    public static RazaResponseDto ToDto(Raza r) =>
        new(r.Nombre, r.Pelaje, r.PesoPromedio, r.Contextura);

    public static Raza ToEntity(RazaCreateDto dto) => new()
    {
        Nombre = dto.Nombre,
        Pelaje = dto.Pelaje,
        PesoPromedio = dto.PesoPromedio,
        Contextura = dto.Contextura
    };
}
