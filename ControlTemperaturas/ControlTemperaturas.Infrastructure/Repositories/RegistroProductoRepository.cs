using Microsoft.EntityFrameworkCore;
using ControlTemperaturas.Application.Interfaces;
using ControlTemperaturas.Domain.Entities;
using ControlTemperaturas.Infrastructure.Data;

namespace ControlTemperaturas.Infrastructure.Repositories;

public class RegistroProductoRepository : IRegistroProductoRepository
{
    private readonly ApplicationDbContext _context;

    public RegistroProductoRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IEnumerable<RegistroProducto>> GetByFormularioIdAsync(int formularioId)
    {
        return await _context.RegistrosProducto
            .Where(r => r.FormularioId == formularioId)
            .OrderBy(r => r.NumeroCoche)
            .ToListAsync();
    }

    public async Task<RegistroProducto> AddAsync(RegistroProducto registro)
    {
        await _context.RegistrosProducto.AddAsync(registro);
        return registro;
    }

    public async Task UpdateAsync(RegistroProducto registro)
    {
        _context.RegistrosProducto.Update(registro);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var registro = await _context.RegistrosProducto.FindAsync(id);
        if (registro != null)
        {
            _context.RegistrosProducto.Remove(registro);
        }
    }

    public async Task DeleteByFormularioIdAsync(int formularioId)
    {
        var registros = await _context.RegistrosProducto
            .Where(r => r.FormularioId == formularioId)
            .ToListAsync();
        
        _context.RegistrosProducto.RemoveRange(registros);
    }
}