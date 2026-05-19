using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class TipoAnimalRepositorio : ITipoAnimalRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public TipoAnimalRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<TipoAnimal>> ObtenerTodosAsync() =>
        await _ctx.TipoAnimales.ToListAsync();

    public async Task<TipoAnimal?> ObtenerPorIdAsync(int id) =>
        await _ctx.TipoAnimales.FindAsync(id);

    public async Task<TipoAnimal> CrearAsync(TipoAnimal tipoAnimal)
    {
        _ctx.TipoAnimales.Add(tipoAnimal);
        await _ctx.SaveChangesAsync();
        return tipoAnimal;
    }

    public async Task<TipoAnimal?> ActualizarAsync(int id, TipoAnimal datos)
    {
        var tipoAnimal = await _ctx.TipoAnimales.FindAsync(id);
        if (tipoAnimal is null) return null;

        tipoAnimal.Nombre = datos.Nombre;
        tipoAnimal.TipoEspecie = datos.TipoEspecie;

        await _ctx.SaveChangesAsync();
        return tipoAnimal;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var tipoAnimal = await _ctx.TipoAnimales.FindAsync(id);
        if (tipoAnimal is null) return false;

        _ctx.TipoAnimales.Remove(tipoAnimal);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
