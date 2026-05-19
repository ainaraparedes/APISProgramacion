using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class DuenoEndpoints
{
    public static void MapDuenoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/duenos").WithTags("Dueños");

        group.MapGet("/", async (DuenoLogica logica) =>
            Results.Ok(await logica.ObtenerTodosAsync()));

        group.MapGet("/{dni}", async (string dni, DuenoLogica logica) =>
        {
            var resultado = await logica.ObtenerPorDniAsync(dni);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"Dueño con DNI {dni} no encontrado." })
                : Results.Ok(resultado);
        });

        group.MapPost("/", async (DuenoCreateDto dto, DuenoLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(dto);
            return status switch
            {
                409 => Results.Conflict(new { mensaje = error }),
                _ => Results.Created($"/api/duenos/{resultado!.Dni}", resultado)
            };
        });

        group.MapPut("/{dni}", async (string dni, DuenoUpdateDto dto, DuenoLogica logica) =>
        {
            var (resultado, error) = await logica.ActualizarAsync(dni, dto);
            return resultado is null
                ? Results.NotFound(new { mensaje = error })
                : Results.Ok(resultado);
        });

        group.MapDelete("/{dni}", async (string dni, DuenoLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(dni);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
