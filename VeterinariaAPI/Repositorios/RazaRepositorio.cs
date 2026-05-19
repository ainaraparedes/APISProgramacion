using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class RazaRepositorio : IRazaRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public RazaRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Raza>> ObtenerTodosAsync() =>
        await _ctx.Razas.ToListAsync();

    public async Task<Raza?> ObtenerPorNombreAsync(string nombre) =>
        await _ctx.Razas.FindAsync(nombre);

    public async Task<bool> ExisteAsync(string nombre) =>
        await _ctx.Razas.AnyAsync(r => r.Nombre == nombre);

    public async Task<Raza> CrearAsync(Raza raza)
    {
        _ctx.Razas.Add(raza);
        await _ctx.SaveChangesAsync();
        return raza;
    }

    public async Task<Raza?> ActualizarAsync(string nombre, Raza datos)
    {
        var raza = await _ctx.Razas.FindAsync(nombre);
        if (raza is null) return null;

        raza.Pelaje = datos.Pelaje;
        raza.PesoPromedio = datos.PesoPromedio;
        raza.Contextura = datos.Contextura;

        await _ctx.SaveChangesAsync();
        return raza;
    }

    public async Task<bool> EliminarAsync(string nombre)
    {
        var raza = await _ctx.Razas.FindAsync(nombre);
        if (raza is null) return false;

        _ctx.Razas.Remove(raza);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
