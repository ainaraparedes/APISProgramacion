using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class AnimalEndpoints
{
    public static void MapAnimalEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/animales").WithTags("Animales");

        group.MapGet("/", async (AnimalLogica logica) =>
            Results.Ok(await logica.ObtenerTodosAsync()));

        group.MapGet("/{id:int}", async (int id, AnimalLogica logica) =>
        {
            var resultado = await logica.ObtenerPorIdAsync(id);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"Animal con id {id} no encontrado." })
                : Results.Ok(resultado);
        });

        group.MapPost("/", async (AnimalCreateDto dto, AnimalLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(dto);
            return status switch
            {
                404 => Results.NotFound(new { mensaje = error }),
                _ => Results.Created($"/api/animales/{resultado!.Id}", resultado)
            };
        });

        group.MapPut("/{id:int}", async (int id, AnimalUpdateDto dto, AnimalLogica logica) =>
        {
            var (resultado, error, status) = await logica.ActualizarAsync(id, dto);
            return status switch
            {
                404 => Results.NotFound(new { mensaje = error }),
                _ => Results.Ok(resultado)
            };
        });

        group.MapDelete("/{id:int}", async (int id, AnimalLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(id);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
