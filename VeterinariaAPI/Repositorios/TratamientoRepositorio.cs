using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class TratamientoRepositorio : ITratamientoRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public TratamientoRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Tratamiento>> ObtenerTodosAsync() =>
        await _ctx.Tratamientos.ToListAsync();

    public async Task<Tratamiento?> ObtenerPorIdAsync(int id) =>
        await _ctx.Tratamientos.FindAsync(id);

    public async Task<Tratamiento> CrearAsync(Tratamiento tratamiento)
    {
        _ctx.Tratamientos.Add(tratamiento);
        await _ctx.SaveChangesAsync();
        return tratamiento;
    }

    public async Task<Tratamiento?> ActualizarAsync(int id, Tratamiento datos)
    {
        var tratamiento = await _ctx.Tratamientos.FindAsync(id);
        if (tratamiento is null) return null;

        tratamiento.AnimalId = datos.AnimalId;
        tratamiento.Nombre = datos.Nombre;
        tratamiento.Fecha = datos.Fecha;
        tratamiento.Observacion = datos.Observacion;
        tratamiento.Indicaciones = datos.Indicaciones;
        tratamiento.Medicamentos = datos.Medicamentos;

        await _ctx.SaveChangesAsync();
        return tratamiento;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var tratamiento = await _ctx.Tratamientos.FindAsync(id);
        if (tratamiento is null) return false;

        _ctx.Tratamientos.Remove(tratamiento);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
