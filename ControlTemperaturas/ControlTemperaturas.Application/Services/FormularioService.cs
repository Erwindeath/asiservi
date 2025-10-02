using ControlTemperaturas.Application.DTOs;
using ControlTemperaturas.Application.Interfaces;
using ControlTemperaturas.Domain.Entities;

namespace ControlTemperaturas.Application.Services;

public class FormularioService : IFormularioService
{
    private readonly IUnitOfWork _unitOfWork;

    public FormularioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<FormularioResponse> CrearFormularioAsync(CrearFormularioRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var formulario = new FormularioControl
        {
            Destino = request.Destino,
            FechaDescongelacion = request.FechaDescongelacion.Date,
            FechaProduccion = request.FechaProduccion.Date,
            RealizadoPor = string.IsNullOrWhiteSpace(request.RealizadoPor) ? null : request.RealizadoPor.Trim(),
            RevisadoPor = null,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var formularioCreado = await _unitOfWork.Formularios.AddAsync(formulario);
            await _unitOfWork.SaveChangesAsync();

            foreach (var registroRequest in request.Registros)
            {
                var registro = new RegistroProducto
                {
                    FormularioId = formularioCreado.Id,
                    NumeroCoche = registroRequest.NumeroCoche,
                    CodigoProducto = registroRequest.CodigoProducto,
                    HoraInicioDescongelado = registroRequest.HoraInicioDescongelado,
                    TemperaturaProducto = registroRequest.TemperaturaProducto,
                    TemperaturaDuranteProceso = registroRequest.TemperaturaDuranteProceso,
                    HoraInicioConsumo = registroRequest.HoraInicioConsumo,
                    HoraFinalConsumo = registroRequest.HoraFinalConsumo,
                    Observaciones = registroRequest.Observaciones,
                    FechaCreacion = DateTime.Now
                };

                await _unitOfWork.Registros.AddAsync(registro);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return await ObtenerFormularioPorIdAsync(formularioCreado.Id) 
                ?? throw new Exception("Error al crear el formulario");
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<FormularioResponse> ActualizarFormularioAsync(int id, ActualizarFormularioRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var formulario = await _unitOfWork.Formularios.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Formulario con ID {id} no encontrado");

        formulario.Destino = request.Destino;
        formulario.FechaDescongelacion = request.FechaDescongelacion.Date;
        formulario.FechaProduccion = request.FechaProduccion.Date;
        formulario.RealizadoPor = string.IsNullOrWhiteSpace(request.RealizadoPor) ? null : request.RealizadoPor.Trim();
        if (!string.IsNullOrWhiteSpace(request.RevisadoPor))
        {
            formulario.RevisadoPor = request.RevisadoPor!.Trim();
        }
        formulario.FechaActualizacion = DateTime.Now;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Formularios.UpdateAsync(formulario);
            await _unitOfWork.Registros.DeleteByFormularioIdAsync(id);

            foreach (var registroRequest in request.Registros)
            {
                var registro = new RegistroProducto
                {
                    FormularioId = id,
                    NumeroCoche = registroRequest.NumeroCoche,
                    CodigoProducto = registroRequest.CodigoProducto,
                    HoraInicioDescongelado = registroRequest.HoraInicioDescongelado,
                    TemperaturaProducto = registroRequest.TemperaturaProducto,
                    TemperaturaDuranteProceso = registroRequest.TemperaturaDuranteProceso,
                    HoraInicioConsumo = registroRequest.HoraInicioConsumo,
                    HoraFinalConsumo = registroRequest.HoraFinalConsumo,
                    Observaciones = registroRequest.Observaciones,
                    FechaCreacion = DateTime.Now
                };

                await _unitOfWork.Registros.AddAsync(registro);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return await ObtenerFormularioPorIdAsync(id) 
                ?? throw new Exception("Error al actualizar el formulario");
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<FormularioResponse?> ObtenerFormularioPorIdAsync(int id)
    {
        var formulario = await _unitOfWork.Formularios.GetByIdAsync(id);
        if (formulario == null) return null;

        var registros = await _unitOfWork.Registros.GetByFormularioIdAsync(id);

        return new FormularioResponse
        {
            Id = formulario.Id,
            Destino = formulario.Destino,
            FechaDescongelacion = formulario.FechaDescongelacion,
            FechaProduccion = formulario.FechaProduccion,
            RealizadoPor = formulario.RealizadoPor,
            RevisadoPor = formulario.RevisadoPor,
            FechaCreacion = formulario.FechaCreacion,
            TotalRegistros = registros.Count(),
            Registros = registros.Select(r => new RegistroProductoResponse
            {
                Id = r.Id,
                NumeroCoche = r.NumeroCoche,
                CodigoProducto = r.CodigoProducto,
                HoraInicioDescongelado = r.HoraInicioDescongelado,
                TemperaturaProducto = r.TemperaturaProducto,
                TemperaturaDuranteProceso = r.TemperaturaDuranteProceso,
                HoraInicioConsumo = r.HoraInicioConsumo,
                HoraFinalConsumo = r.HoraFinalConsumo,
                Observaciones = r.Observaciones
            }).ToList()
        };
    }

    public async Task<IEnumerable<FormularioListResponse>> ObtenerFormulariosAsync(
        DateTime? fechaInicio, DateTime? fechaFin, string? destino)
    {
        var formularios = await _unitOfWork.Formularios.GetAllAsync(fechaInicio, fechaFin, destino);

        var responses = new List<FormularioListResponse>();
        foreach (var formulario in formularios)
        {
            var registros = await _unitOfWork.Registros.GetByFormularioIdAsync(formulario.Id);
            responses.Add(new FormularioListResponse
            {
                Id = formulario.Id,
                Destino = formulario.Destino,
                FechaDescongelacion = formulario.FechaDescongelacion,
                FechaProduccion = formulario.FechaProduccion,
                RealizadoPor = formulario.RealizadoPor,
                RevisadoPor = formulario.RevisadoPor,
                TotalRegistros = registros.Count()
            });
        }

        return responses;
    }

    public async Task<FormularioResponse> RevisarFormularioAsync(int id, RevisarFormularioRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        var formulario = await _unitOfWork.Formularios.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Formulario con ID {id} no encontrado");

        if (!string.IsNullOrWhiteSpace(request.RevisadoPor))
        {
            formulario.RevisadoPor = request.RevisadoPor!.Trim();
        }
        formulario.FechaActualizacion = DateTime.Now;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Formularios.UpdateAsync(formulario);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }

        return await ObtenerFormularioPorIdAsync(id)
            ?? throw new Exception("Error al actualizar la revision del formulario");
    }
    public async Task EliminarFormularioAsync(int id)
    {
        var formulario = await _unitOfWork.Formularios.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Formulario con ID {id} no encontrado");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Registros.DeleteByFormularioIdAsync(id);
            await _unitOfWork.Formularios.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}












