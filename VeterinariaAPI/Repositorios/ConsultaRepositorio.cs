using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class ConsultaRepositorio : IConsultaRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public ConsultaRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Consulta>> ObtenerPorAnimalAsync(int animalId) =>
        await _ctx.Consultas.Where(c => c.AnimalId == animalId).ToListAsync();

    public async Task<Consulta?> ObtenerPorIdAsync(int id) =>
        await _ctx.Consultas.FindAsync(id);

    public async Task<Consulta> CrearAsync(Consulta consulta)
    {
        _ctx.Consultas.Add(consulta);
        await _ctx.SaveChangesAsync();
        return consulta;
    }

    public async Task<Consulta?> ActualizarAsync(int id, Consulta datos)
    {
        var consulta = await _ctx.Consultas.FindAsync(id);
        if (consulta is null) return null;

        consulta.Fecha = datos.Fecha;
        consulta.Motivo = datos.Motivo;
        consulta.Tratamiento = datos.Tratamiento;
        consulta.Medicamentos = datos.Medicamentos;

        await _ctx.SaveChangesAsync();
        return consulta;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var consulta = await _ctx.Consultas.FindAsync(id);
        if (consulta is null) return false;

        _ctx.Consultas.Remove(consulta);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
