using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Datos;
using VeterinariaAPI.Entidades;
using VeterinariaAPI.Repositorios.Interfaces;

namespace VeterinariaAPI.Repositorios;

public class AnimalRepositorio : IAnimalRepositorio
{
    private readonly VeterinariaDbContext _ctx;

    public AnimalRepositorio(VeterinariaDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Animal>> ObtenerTodosAsync() =>
        await _ctx.Animales.Include(a => a.Dueno).ToListAsync();

    public async Task<Animal?> ObtenerPorIdAsync(int id) =>
        await _ctx.Animales.Include(a => a.Dueno).FirstOrDefaultAsync(a => a.Id == id);

    public async Task<Animal> CrearAsync(Animal animal)
    {
        _ctx.Animales.Add(animal);
        await _ctx.SaveChangesAsync();
        await _ctx.Entry(animal).Reference(a => a.Dueno).LoadAsync();
        return animal;
    }

    public async Task<Animal?> ActualizarAsync(int id, Animal datos)
    {
        var animal = await _ctx.Animales.FindAsync(id);
        if (animal is null) return null;

        animal.TipoAnimal = datos.TipoAnimal;
        animal.Nombre = datos.Nombre;
        animal.Raza = datos.Raza;
        animal.Edad = datos.Edad;
        animal.Sexo = datos.Sexo;
        animal.DuenoDni = datos.DuenoDni;

        await _ctx.SaveChangesAsync();
        await _ctx.Entry(animal).Reference(a => a.Dueno).LoadAsync();
        return animal;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var animal = await _ctx.Animales.FindAsync(id);
        if (animal is null) return false;

        _ctx.Animales.Remove(animal);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
