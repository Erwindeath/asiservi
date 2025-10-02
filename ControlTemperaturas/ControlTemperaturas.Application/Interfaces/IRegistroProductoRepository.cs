using ControlTemperaturas.Domain.Entities;

namespace ControlTemperaturas.Application.Interfaces;

public interface IRegistroProductoRepository
{
    Task<IEnumerable<RegistroProducto>> GetByFormularioIdAsync(int formularioId);
    Task<RegistroProducto> AddAsync(RegistroProducto registro);
    Task UpdateAsync(RegistroProducto registro);
    Task DeleteAsync(int id);
    Task DeleteByFormularioIdAsync(int formularioId);
}