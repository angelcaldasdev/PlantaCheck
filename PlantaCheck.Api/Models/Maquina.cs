namespace PlantaCheck.Api.Models;

public class Maquina
{
    public int Id { get; set; }
    public required string Codigo { get; set; }
    public required string Nombre { get; set; }
    public string? Area { get; set; }
    public List<Incidencia> Incidencias { get; } = [];
}
