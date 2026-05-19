using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Logica.Logicas;

public class RazaLogica
{
    private readonly IRazaRepositorio _repo;

    public RazaLogica(IRazaRepositorio repo) => _repo = repo;

    public async Task<IEnumerable<RazaResponseDto>> ObtenerTodosAsync() =>
        (await _repo.ObtenerTodosAsync()).Select(RazaMapper.ToDto);

    public async Task<RazaResponseDto?> ObtenerPorNombreAsync(string nombre)
    {
        var raza = await _repo.ObtenerPorNombreAsync(nombre);
        return raza is null ? null : RazaMapper.ToDto(raza);
    }

    public async Task<(RazaResponseDto? resultado, string? error, int statusCode)> CrearAsync(RazaCreateDto dto)
    {
        if (await _repo.ExisteAsync(dto.Nombre))
            return (null, $"Ya existe una raza con nombre '{dto.Nombre}'.", 409);

        var raza = await _repo.CrearAsync(RazaMapper.ToEntity(dto));
        return (RazaMapper.ToDto(raza), null, 201);
    }

    public async Task<(RazaResponseDto? resultado, string? error)> ActualizarAsync(string nombre, RazaUpdateDto dto)
    {
        var entidad = new Entidades.Raza
        {
            Nombre = nombre,
            Pelaje = dto.Pelaje,
            PesoPromedio = dto.PesoPromedio,
            Contextura = dto.Contextura
        };

        var actualizado = await _repo.ActualizarAsync(nombre, entidad);
        if (actualizado is null) return (null, $"Raza '{nombre}' no encontrada.");

        return (RazaMapper.ToDto(actualizado), null);
    }

    public async Task<(bool eliminado, string? error)> EliminarAsync(string nombre)
    {
        var eliminado = await _repo.EliminarAsync(nombre);
        return eliminado ? (true, null) : (false, $"Raza '{nombre}' no encontrada.");
    }
}
