namespace VeterinariaAPI.Entidades;

public class Medicamento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Dosis { get; set; } = string.Empty;
}
