
namespace ControlTemperaturas.Domain.Entities;

public class FormularioControl
{
    public int Id { get; set; }
    public string Destino { get; set; } = string.Empty;
    public DateTime FechaDescongelacion { get; set; }
    public DateTime FechaProduccion { get; set; }
    public string? RealizadoPor { get; set; }
    public string? RevisadoPor { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    
    // Navegación
    public virtual ICollection<RegistroProducto> Registros { get; set; } = new List<RegistroProducto>();
}
