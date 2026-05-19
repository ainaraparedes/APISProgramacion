using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class MedicamentoRepositorio : IMedicamentoRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public MedicamentoRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Medicamento>> ObtenerTodosAsync() =>
        await _ctx.Medicamentos.ToListAsync();

    public async Task<Medicamento?> ObtenerPorIdAsync(int id) =>
        await _ctx.Medicamentos.FindAsync(id);

    public async Task<Medicamento> CrearAsync(Medicamento medicamento)
    {
        _ctx.Medicamentos.Add(medicamento);
        await _ctx.SaveChangesAsync();
        return medicamento;
    }

    public async Task<Medicamento?> ActualizarAsync(int id, Medicamento datos)
    {
        var medicamento = await _ctx.Medicamentos.FindAsync(id);
        if (medicamento is null) return null;

        medicamento.Nombre = datos.Nombre;
        medicamento.Tipo = datos.Tipo;
        medicamento.Dosis = datos.Dosis;

        await _ctx.SaveChangesAsync();
        return medicamento;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var medicamento = await _ctx.Medicamentos.FindAsync(id);
        if (medicamento is null) return false;

        _ctx.Medicamentos.Remove(medicamento);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
