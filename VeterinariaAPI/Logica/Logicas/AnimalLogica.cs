using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class AnimalLogica
{
    private readonly IAnimalRepositorio _animalRepo;
    private readonly IDuenoRepositorio _duenoRepo;

    public AnimalLogica(IAnimalRepositorio animalRepo, IDuenoRepositorio duenoRepo)
    {
        _animalRepo = animalRepo;
        _duenoRepo = duenoRepo;
    }

    public async Task<IEnumerable<AnimalResponseDto>> ObtenerTodosAsync() =>
        (await _animalRepo.ObtenerTodosAsync()).Select(AnimalMapper.ToDto);

    public async Task<AnimalResponseDto?> ObtenerPorIdAsync(int id)
    {
        var animal = await _animalRepo.ObtenerPorIdAsync(id);
        return animal is null ? null : AnimalMapper.ToDto(animal);
    }

    public async Task<(AnimalResponseDto? resultado, string? error, int statusCode)> CrearAsync(AnimalCreateDto dto)
    {
        if (!string.IsNullOrEmpty(dto.DuenoDni) && !await _duenoRepo.ExisteAsync(dto.DuenoDni))
            return (null, $"Dueño con DNI {dto.DuenoDni} no encontrado.", 404);

        var animal = await _animalRepo.CrearAsync(AnimalMapper.ToEntity(dto));
        return (AnimalMapper.ToDto(animal), null, 201);
    }

    public async Task<(AnimalResponseDto? resultado, string? error, int statusCode)> ActualizarAsync(int id, AnimalUpdateDto dto)
    {
        if (!string.IsNullOrEmpty(dto.DuenoDni) && !await _duenoRepo.ExisteAsync(dto.DuenoDni))
            return (null, $"Dueño con DNI {dto.DuenoDni} no encontrado.", 404);

        var entidad = new Entidades.Animal
        {
            TipoAnimal = dto.TipoAnimal,
            Nombre = dto.Nombre,
            Raza = dto.Raza,
            Edad = dto.Edad,
            Sexo = dto.Sexo,
            DuenoDni = dto.DuenoDni
        };

        var actualizado = await _animalRepo.ActualizarAsync(id, entidad);
        if (actualizado is null) return (null, $"Animal con id {id} no encontrado.", 404);

        return (AnimalMapper.ToDto(actualizado), null, 200);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(int id)
    {
        var eliminado = await _animalRepo.EliminarAsync(id);
        return eliminado ? (true, null) : (false, $"Animal con id {id} no encontrado.");
    }
}
