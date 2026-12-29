namespace PlantaCheck.Api.Models;

public class Incidencia
{
    public int Id { get; set; }
    public int MaquinaId { get; set; }
    public Maquina? Maquina { get; set; }
    public required string Descripcion { get; set; }
    public string? CausaRaiz { get; set; }
    public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Abierta;
    public DateTime Inicio { get; set; }
    public DateTime? Fin { get; set; }
    public double? MinutosParada => (Fin - Inicio)?.TotalMinutes;
}
