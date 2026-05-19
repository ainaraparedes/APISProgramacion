using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class TipoAnimalEndpoints
{
    public static void MapTipoAnimalEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/tipoAnimales").WithTags("Tipo de Animales");

        group.MapGet("/", async (TipoAnimalLogica logica) =>
            Results.Ok(await logica.ObtenerTodosAsync()));

        group.MapGet("/{id:int}", async (int id, TipoAnimalLogica logica) =>
        {
            var resultado = await logica.ObtenerPorIdAsync(id);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"TipoAnimal con id {id} no encontrado." })
                : Results.Ok(resultado);
        });

        group.MapPost("/", async (TipoAnimalCreateDto dto, TipoAnimalLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(dto);
            return status switch
            {
                422 => Results.UnprocessableEntity(new { mensaje = error }),
                _ => Results.Created($"/api/tipoAnimales/{resultado!.Id}", resultado)
            };
        });

        group.MapPut("/{id:int}", async (int id, TipoAnimalUpdateDto dto, TipoAnimalLogica logica) =>
        {
            var (resultado, error) = await logica.ActualizarAsync(id, dto);
            return resultado is null
                ? Results.NotFound(new { mensaje = error })
                : Results.Ok(resultado);
        });

        group.MapDelete("/{id:int}", async (int id, TipoAnimalLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(id);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
