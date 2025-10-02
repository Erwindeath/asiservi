namespace ControlTemperaturas.Application.DTOs;

public class FormularioResponse
{
    public int Id { get; set; }
    public string Destino { get; set; } = string.Empty;
    public DateTime FechaDescongelacion { get; set; }
    public DateTime FechaProduccion { get; set; }
    public string? RealizadoPor { get; set; }
    public string? RevisadoPor { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int TotalRegistros { get; set; }
    public List<RegistroProductoResponse> Registros { get; set; } = new();
}

public class RegistroProductoResponse
{
    public int Id { get; set; }
    public int NumeroCoche { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public TimeSpan HoraInicioDescongelado { get; set; }
    public decimal TemperaturaProducto { get; set; }
    public decimal? TemperaturaDuranteProceso { get; set; }
    public TimeSpan? HoraInicioConsumo { get; set; }
    public TimeSpan? HoraFinalConsumo { get; set; }
    public string? Observaciones { get; set; }
}

public class FormularioListResponse
{
    public int Id { get; set; }
    public string Destino { get; set; } = string.Empty;
    public DateTime FechaDescongelacion { get; set; }
    public DateTime FechaProduccion { get; set; }
    public string? RealizadoPor { get; set; }
    public string? RevisadoPor { get; set; }
    public int TotalRegistros { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
}

