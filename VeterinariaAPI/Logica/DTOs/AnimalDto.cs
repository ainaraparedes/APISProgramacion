using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record DuenoSimpleDto(string Dni, string Nombre, string Apellido);

public record AnimalResponseDto(
    int Id,
    string TipoAnimal,
    string Nombre,
    string Raza,
    int Edad,
    string Sexo,
    DuenoSimpleDto? Dueno
);

public record AnimalCreateDto(
    string TipoAnimal,
    string Nombre,
    string Raza,
    int Edad,
    string Sexo,
    string? DuenoDni
);

public record AnimalUpdateDto(
    string TipoAnimal,
    string Nombre,
    string Raza,
    int Edad,
    string Sexo,
    string? DuenoDni
);

public static class AnimalMapper
{
    public static AnimalResponseDto ToDto(Animal a) =>
        new(a.Id, a.TipoAnimal, a.Nombre, a.Raza, a.Edad, a.Sexo,
            a.Dueno is not null ? new DuenoSimpleDto(a.Dueno.Dni, a.Dueno.Nombre, a.Dueno.Apellido) : null);

    public static Animal ToEntity(AnimalCreateDto dto) => new()
    {
        TipoAnimal = dto.TipoAnimal,
        Nombre = dto.Nombre,
        Raza = dto.Raza,
        Edad = dto.Edad,
        Sexo = dto.Sexo,
        DuenoDni = dto.DuenoDni
    };
}
