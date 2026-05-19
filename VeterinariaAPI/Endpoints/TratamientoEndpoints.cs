using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class TratamientoEndpoints
{
    public static void MapTratamientoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/tratamientos").WithTags("Tratamientos");

        group.MapGet("/", async (TratamientoLogica logica) =>
            Results.Ok(await logica.ObtenerTodosAsync()));

        group.MapGet("/{id:int}", async (int id, TratamientoLogica logica) =>
        {
            var resultado = await logica.ObtenerPorIdAsync(id);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"Tratamiento con id {id} no encontrado." })
                : Results.Ok(resultado);
        });

        group.MapPost("/", async (TratamientoCreateDto dto, TratamientoLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(dto);
            return status switch
            {
                404 => Results.NotFound(new { mensaje = error }),
                422 => Results.UnprocessableEntity(new { mensaje = error }),
                _ => Results.Created($"/api/tratamientos/{resultado!.Id}", resultado)
            };
        });

        group.MapPut("/{id:int}", async (int id, TratamientoUpdateDto dto, TratamientoLogica logica) =>
        {
            var (resultado, error, status) = await logica.ActualizarAsync(id, dto);
            return status switch
            {
                404 => Results.NotFound(new { mensaje = error }),
                422 => Results.UnprocessableEntity(new { mensaje = error }),
                _ => Results.Ok(resultado)
            };
        });

        group.MapDelete("/{id:int}", async (int id, TratamientoLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(id);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
