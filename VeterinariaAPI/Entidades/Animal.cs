namespace VeterinariaAPI.Entidades;

public class Animal
{
    public int Id { get; set; }
    public string TipoAnimal { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Raza { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Sexo { get; set; } = string.Empty;
    public string? DuenoDni { get; set; }
    public Dueno? Dueno { get; set; }
}
