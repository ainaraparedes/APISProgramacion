using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class MedicamentoEndpoints
{
    public static void MapMedicamentoEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/medicamentos").WithTags("Medicamentos");

        group.MapGet("/", async (MedicamentoLogica logica) =>
            Results.Ok(await logica.ObtenerTodosAsync()));

        group.MapGet("/{id:int}", async (int id, MedicamentoLogica logica) =>
        {
            var resultado = await logica.ObtenerPorIdAsync(id);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"Medicamento con id {id} no encontrado." })
                : Results.Ok(resultado);
        });

        group.MapPost("/", async (MedicamentoCreateDto dto, MedicamentoLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(dto);
            return status switch
            {
                422 => Results.UnprocessableEntity(new { mensaje = error }),
                _ => Results.Created($"/api/medicamentos/{resultado!.Id}", resultado)
            };
        });

        group.MapPut("/{id:int}", async (int id, MedicamentoUpdateDto dto, MedicamentoLogica logica) =>
        {
            var (resultado, error) = await logica.ActualizarAsync(id, dto);
            return resultado is null
                ? Results.NotFound(new { mensaje = error })
                : Results.Ok(resultado);
        });

        group.MapDelete("/{id:int}", async (int id, MedicamentoLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(id);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
