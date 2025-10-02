namespace ControlTemperaturas.Domain.Entities;

public class RegistroProducto
{
    public int Id { get; set; }
    public int FormularioId { get; set; }
    public int NumeroCoche { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public TimeSpan HoraInicioDescongelado { get; set; }
    public decimal TemperaturaProducto { get; set; } 
    public decimal? TemperaturaDuranteProceso { get; set; }
    public TimeSpan? HoraInicioConsumo { get; set; }
    public TimeSpan? HoraFinalConsumo { get; set; }
    public string? Observaciones { get; set; }
    public DateTime FechaCreacion { get; set; }

    // Navegación
    public virtual FormularioControl? Formulario { get; set; }
}