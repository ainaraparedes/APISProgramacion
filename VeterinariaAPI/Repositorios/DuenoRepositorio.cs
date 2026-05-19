using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class DuenoRepositorio : IDuenoRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public DuenoRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Dueno>> ObtenerTodosAsync() =>
        await _ctx.Duenos.ToListAsync();

    public async Task<Dueno?> ObtenerPorDniAsync(string dni) =>
        await _ctx.Duenos.FindAsync(dni);

    public async Task<bool> ExisteAsync(string dni) =>
        await _ctx.Duenos.AnyAsync(d => d.Dni == dni);

    public async Task<Dueno> CrearAsync(Dueno dueno)
    {
        _ctx.Duenos.Add(dueno);
        await _ctx.SaveChangesAsync();
        return dueno;
    }

    public async Task<Dueno?> ActualizarAsync(string dni, Dueno datos)
    {
        var dueno = await _ctx.Duenos.FindAsync(dni);
        if (dueno is null) return null;

        dueno.Nombre = datos.Nombre;
        dueno.Apellido = datos.Apellido;

        await _ctx.SaveChangesAsync();
        return dueno;
    }

    public async Task<bool> EliminarAsync(string dni)
    {
        var dueno = await _ctx.Duenos.FindAsync(dni);
        if (dueno is null) return false;

        _ctx.Duenos.Remove(dueno);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
