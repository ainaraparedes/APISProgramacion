using VeterinariaAPI.Logica.DTOs;
using VeterinariaAPI.Logica.Logicas;

namespace VeterinariaAPI.Endpoints;

public static class ConsultaEndpoints
{
    public static void MapConsultaEndpoints(this WebApplication app)
    {
        var animalGroup = app.MapGroup("/api/animales/{animalId:int}/consultas").WithTags("Consultas");
        var consultaGroup = app.MapGroup("/api/consultas").WithTags("Consultas");

        // GET /api/animales/{animalId}/consultas
        animalGroup.MapGet("/", async (int animalId, ConsultaLogica logica) =>
        {
            var (resultado, error) = await logica.ObtenerPorAnimalAsync(animalId);
            return resultado is null
                ? Results.NotFound(new { mensaje = error })
                : Results.Ok(resultado);
        });

        // POST /api/animales/{animalId}/consultas
        animalGroup.MapPost("/", async (int animalId, ConsultaCreateDto dto, ConsultaLogica logica) =>
        {
            var (resultado, error, status) = await logica.CrearAsync(animalId, dto);
            return status switch
            {
                404 => Results.NotFound(new { mensaje = error }),
                422 => Results.UnprocessableEntity(new { mensaje = error }),
                _ => Results.Created($"/api/consultas/{resultado!.Id}", resultado)
            };
        });

        // GET /api/consultas/{id}
        consultaGroup.MapGet("/{id:int}", async (int id, ConsultaLogica logica) =>
        {
            var resultado = await logica.ObtenerPorIdAsync(id);
            return resultado is null
                ? Results.NotFound(new { mensaje = $"Consulta con id {id} no encontrada." })
                : Results.Ok(resultado);
        });

        // PUT /api/consultas/{id}
        consultaGroup.MapPut("/{id:int}", async (int id, ConsultaUpdateDto dto, ConsultaLogica logica) =>
        {
            var (resultado, error, status) = await logica.ActualizarAsync(id, dto);
            return status switch
            {
                422 => Results.UnprocessableEntity(new { mensaje = error }),
                404 => Results.NotFound(new { mensaje = error }),
                _ => Results.Ok(resultado)
            };
        });

        // DELETE /api/consultas/{id}
        consultaGroup.MapDelete("/{id:int}", async (int id, ConsultaLogica logica) =>
        {
            var (eliminado, error) = await logica.EliminarAsync(id);
            return eliminado
                ? Results.NoContent()
                : Results.NotFound(new { mensaje = error });
        });
    }
}
