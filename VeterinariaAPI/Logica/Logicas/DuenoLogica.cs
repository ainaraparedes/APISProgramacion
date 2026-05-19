using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class DuenoLogica
{
    private readonly IDuenoRepositorio _repo;

    public DuenoLogica(IDuenoRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<DuenoResponseDto>> ObtenerTodosAsync() =>
        (await _repo.ObtenerTodosAsync()).Select(DuenoMapper.ToDto);

    public async Task<DuenoResponseDto?> ObtenerPorDniAsync(string dni)
    {
        var dueno = await _repo.ObtenerPorDniAsync(dni);
        return dueno is null ? null : DuenoMapper.ToDto(dueno);
    }

    public async Task<(DuenoResponseDto? resultado, string? error, int statusCode)> CrearAsync(DuenoCreateDto dto)
    {
        if (await _repo.ExisteAsync(dto.Dni))
            return (null, $"Ya existe un dueño con DNI {dto.Dni}.", 409);

        var dueno = await _repo.CrearAsync(DuenoMapper.ToEntity(dto));
        return (DuenoMapper.ToDto(dueno), null, 201);
    }

    public async Task<(DuenoResponseDto? resultado, string? error)> ActualizarAsync(string dni, DuenoUpdateDto dto)
    {
        var entidad = new Entidades.Dueno { Dni = dni, Nombre = dto.Nombre, Apellido = dto.Apellido };
        var actualizado = await _repo.ActualizarAsync(dni, entidad);
        if (actualizado is null) return (null, $"Dueño con DNI {dni} no encontrado.");

        return (DuenoMapper.ToDto(actualizado), null);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(string dni)
    {
        var eliminado = await _repo.EliminarAsync(dni);
        return eliminado ? (true, null) : (false, $"Dueño con DNI {dni} no encontrado.");
    }
}
