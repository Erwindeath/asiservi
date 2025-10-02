using ControlTemperaturas.Domain.Entities;

namespace ControlTemperaturas.Application.Interfaces;

public interface IFormularioRepository
{
    Task<FormularioControl?> GetByIdAsync(int id);
    Task<IEnumerable<FormularioControl>> GetAllAsync(DateTime? fechaInicio, DateTime? fechaFin, string? destino);
    Task<FormularioControl> AddAsync(FormularioControl formulario);
    Task UpdateAsync(FormularioControl formulario);
    Task DeleteAsync(int id);
}