namespace ControlTemperaturas.Application.DTOs;

public class CrearFormularioRequest
{
    public string Destino { get; set; } = string.Empty;
    public DateTime FechaDescongelacion { get; set; }
    public DateTime FechaProduccion { get; set; }
    public string? RealizadoPor { get; set; } 
    public List<CrearRegistroProductoRequest> Registros { get; set; } = new();
}

public class CrearRegistroProductoRequest
{
    public int NumeroCoche { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public TimeSpan HoraInicioDescongelado { get; set; }
    public decimal TemperaturaProducto { get; set; }
    public decimal? TemperaturaDuranteProceso { get; set; }
    public TimeSpan? HoraInicioConsumo { get; set; }
    public TimeSpan? HoraFinalConsumo { get; set; }
    public string? Observaciones { get; set; }
}

public class ActualizarFormularioRequest
{
    public string Destino { get; set; } = string.Empty;
    public DateTime FechaDescongelacion { get; set; }
    public DateTime FechaProduccion { get; set; }
    public string? RealizadoPor { get; set; }
    public string? RevisadoPor { get; set; }
    public List<ActualizarRegistroProductoRequest> Registros { get; set; } = new();
}

public class ActualizarRegistroProductoRequest
{
    public int? Id { get; set; }
    public int NumeroCoche { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public TimeSpan HoraInicioDescongelado { get; set; }
    public decimal TemperaturaProducto { get; set; }
    public decimal? TemperaturaDuranteProceso { get; set; } 
    public TimeSpan? HoraInicioConsumo { get; set; }
    public TimeSpan? HoraFinalConsumo { get; set; }
    public string? Observaciones { get; set; }
}

public class RevisarFormularioRequest
{
    public string RevisadoPor { get; set; } = string.Empty;
}
