using Microsoft.EntityFrameworkCore;
using ControlTemperaturas.Application.Interfaces;
using ControlTemperaturas.Domain.Entities;
using ControlTemperaturas.Infrastructure.Data;

namespace ControlTemperaturas.Infrastructure.Repositories;

public class FormularioRepository : IFormularioRepository
{
    private readonly ApplicationDbContext _context;

    public FormularioRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<FormularioControl?> GetByIdAsync(int id)
    {
        return await _context.FormulariosControl
            .Include(f => f.Registros)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<IEnumerable<FormularioControl>> GetAllAsync(
        DateTime? fechaInicio, DateTime? fechaFin, string? destino)
    {
        var query = _context.FormulariosControl.AsQueryable();

        if (fechaInicio.HasValue)
            query = query.Where(f => f.FechaProduccion >= fechaInicio.Value);

        if (fechaFin.HasValue)
            query = query.Where(f => f.FechaProduccion <= fechaFin.Value);

        if (!string.IsNullOrWhiteSpace(destino))
            query = query.Where(f => f.Destino.Contains(destino));

        return await query
            .OrderByDescending(f => f.FechaProduccion)
            .ToListAsync();
    }

    public async Task<FormularioControl> AddAsync(FormularioControl formulario)
    {
        await _context.FormulariosControl.AddAsync(formulario);
        return formulario;
    }

    public async Task UpdateAsync(FormularioControl formulario)
    {
        _context.FormulariosControl.Update(formulario);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var formulario = await _context.FormulariosControl.FindAsync(id);
        if (formulario != null)
        {
            _context.FormulariosControl.Remove(formulario);
        }
    }
}