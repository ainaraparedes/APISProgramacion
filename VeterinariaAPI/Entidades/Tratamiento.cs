namespace VeterinariaAPI.Entidades;

public class Tratamiento
{
    public int Id { get; set; }
    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Observacion { get; set; } = string.Empty;
    public string Indicaciones { get; set; } = string.Empty;
    public string Medicamentos { get; set; } = string.Empty;
}
