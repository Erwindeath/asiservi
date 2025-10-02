using ControlTemperaturas.Application.DTOs;

namespace ControlTemperaturas.Application.Interfaces;

public interface IFormularioService
{
    Task<FormularioResponse> CrearFormularioAsync(CrearFormularioRequest request);
    Task<FormularioResponse> ActualizarFormularioAsync(int id, ActualizarFormularioRequest request);
    Task<FormularioResponse?> ObtenerFormularioPorIdAsync(int id);
    Task<IEnumerable<FormularioListResponse>> ObtenerFormulariosAsync(DateTime? fechaInicio, DateTime? fechaFin, string? destino);
    Task<FormularioResponse> RevisarFormularioAsync(int id, RevisarFormularioRequest request);
    Task EliminarFormularioAsync(int id);
}


