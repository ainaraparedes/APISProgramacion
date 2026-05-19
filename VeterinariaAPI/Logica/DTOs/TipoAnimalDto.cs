using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Logica.DTOs;

public record TipoAnimalResponseDto(int Id, string Nombre, string TipoEspecie);

public record TipoAnimalCreateDto(string Nombre, string TipoEspecie);

public record TipoAnimalUpdateDto(string Nombre, string TipoEspecie);

public static class TipoAnimalMapper
{
    public static TipoAnimalResponseDto ToDto(TipoAnimal t) => new(t.Id, t.Nombre, t.TipoEspecie);

    public static TipoAnimal ToEntity(TipoAnimalCreateDto dto) => new()
    {
        Nombre = dto.Nombre,
        TipoEspecie = dto.TipoEspecie
    };
}
