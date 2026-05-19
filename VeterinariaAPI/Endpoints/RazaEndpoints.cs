using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class RazaEndpoints
{
    public static void MapRazaEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/razas").WithTags("Razas");

        group.MapGet("/", async (RazaLogica logica) =>
            Results.Ok(await logica.ObtenerTodosAsync()));

        group.MapGet("/{nombre}", async (string nombre, RazaLogica logica) =>
        {
            var resultado = await logica.ObtenerPorNombreAsync(nombre);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"Raza '{nombre}' no encontrada." })
                : Results.Ok(resultado);
        });

        group.MapPost("/", async (RazaCreateDto dto, RazaLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(dto);
            return status switch
            {
                409 => Results.Conflict(new { mensaje = error }),
                _ => Results.Created($"/api/razas/{resultado!.Nombre}", resultado)
            };
        });

        group.MapPut("/{nombre}", async (string nombre, RazaUpdateDto dto, RazaLogica logica) =>
        {
            var (resultado, error) = await logica.ActualizarAsync(nombre, dto);
            return resultado is null
                ? Results.NotFound(new { mensaje = error })
                : Results.Ok(resultado);
        });

        group.MapDelete("/{nombre}", async (string nombre, RazaLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(nombre);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
