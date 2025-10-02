using Microsoft.AspNetCore.Mvc;
using ControlTemperaturas.Application.DTOs;
using ControlTemperaturas.Application.Interfaces;

namespace ControlTemperaturas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FormulariosController : ControllerBase
{
    private readonly IFormularioService _formularioService;
    private readonly ILogger<FormulariosController> _logger;

    public FormulariosController(
        IFormularioService formularioService,
        ILogger<FormulariosController> logger)
    {
        _formularioService = formularioService ?? throw new ArgumentNullException(nameof(formularioService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Obtiene todos los formularios con filtros opcionales
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FormularioListResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<FormularioListResponse>>>> ObtenerFormularios(
        [FromQuery] DateTime? fechaInicio,
        [FromQuery] DateTime? fechaFin,
        [FromQuery] string? destino)
    {
        try
        {
            var formularios = await _formularioService.ObtenerFormulariosAsync(fechaInicio, fechaFin, destino);
            return Ok(new ApiResponse<IEnumerable<FormularioListResponse>>
            {
                Success = true,
                Message = "Formularios obtenidos exitosamente",
                Data = formularios
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener formularios");
            return StatusCode(500, new ApiResponse<IEnumerable<FormularioListResponse>>
            {
                Success = false,
                Message = "Error al obtener formularios",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Obtiene un formulario por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<FormularioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<FormularioResponse>>> ObtenerFormularioPorId(int id)
    {
        try
        {
            var formulario = await _formularioService.ObtenerFormularioPorIdAsync(id);
            
            if (formulario == null)
            {
                return NotFound(new ApiResponse<FormularioResponse>
                {
                    Success = false,
                    Message = $"Formulario con ID {id} no encontrado"
                });
            }

            return Ok(new ApiResponse<FormularioResponse>
            {
                Success = true,
                Message = "Formulario obtenido exitosamente",
                Data = formulario
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener formulario {Id}", id);
            return StatusCode(500, new ApiResponse<FormularioResponse>
            {
                Success = false,
                Message = "Error al obtener formulario",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Crea un nuevo formulario
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FormularioResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<FormularioResponse>>> CrearFormulario(
        [FromBody] CrearFormularioRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<FormularioResponse>
                {
                    Success = false,
                    Message = "Datos inválidos",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()
                });
            }

            var formulario = await _formularioService.CrearFormularioAsync(request);
            
            return CreatedAtAction(
                nameof(ObtenerFormularioPorId),
                new { id = formulario.Id },
                new ApiResponse<FormularioResponse>
                {
                    Success = true,
                    Message = "Formulario creado exitosamente",
                    Data = formulario
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear formulario");
            return StatusCode(500, new ApiResponse<FormularioResponse>
            {
                Success = false,
                Message = "Error al crear formulario",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Actualiza un formulario existente
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<FormularioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<FormularioResponse>>> ActualizarFormulario(
        int id,
        [FromBody] ActualizarFormularioRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<FormularioResponse>
                {
                    Success = false,
                    Message = "Datos inválidos",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()
                });
            }

            var formulario = await _formularioService.ActualizarFormularioAsync(id, request);
            
            return Ok(new ApiResponse<FormularioResponse>
            {
                Success = true,
                Message = "Formulario actualizado exitosamente",
                Data = formulario
            });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Formulario {Id} no encontrado", id);
            return NotFound(new ApiResponse<FormularioResponse>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar formulario {Id}", id);
            return StatusCode(500, new ApiResponse<FormularioResponse>
            {
                Success = false,
                Message = "Error al actualizar formulario",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// <summary>
    /// Marca un formulario como revisado
    /// </summary>
    [HttpPatch("{id}/revisar")]
    [ProducesResponseType(typeof(ApiResponse<FormularioResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<FormularioResponse>>> RevisarFormulario(
        int id,
        [FromBody] RevisarFormularioRequest request)
    {
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.RevisadoPor))
            {
                return BadRequest(new ApiResponse<FormularioResponse>
                {
                    Success = false,
                    Message = "El nombre del revisor es requerido"
                });
            }

            var formulario = await _formularioService.RevisarFormularioAsync(id, request);

            return Ok(new ApiResponse<FormularioResponse>
            {
                Success = true,
                Message = "Formulario revisado correctamente",
                Data = formulario
            });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Formulario {Id} no encontrado", id);
            return NotFound(new ApiResponse<FormularioResponse>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al revisar formulario {Id}", id);
            return StatusCode(500, new ApiResponse<FormularioResponse>
            {
                Success = false,
                Message = "Error al revisar formulario",
                Errors = new List<string> { ex.Message }
            });
        }
    }
    /// <summary>
    /// Elimina un formulario
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> EliminarFormulario(int id)
    {
        try
        {
            await _formularioService.EliminarFormularioAsync(id);
            
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Formulario eliminado exitosamente"
            });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Formulario {Id} no encontrado", id);
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar formulario {Id}", id);
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "Error al eliminar formulario",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}


