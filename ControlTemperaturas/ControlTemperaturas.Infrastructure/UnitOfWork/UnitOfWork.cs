using Microsoft.EntityFrameworkCore.Storage;
using ControlTemperaturas.Application.Interfaces;
using ControlTemperaturas.Infrastructure.Data;
using ControlTemperaturas.Infrastructure.Repositories;

namespace ControlTemperaturas.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    private IFormularioRepository? _formularioRepository;
    private IRegistroProductoRepository? _registroProductoRepository;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IFormularioRepository Formularios
    {
        get
        {
            _formularioRepository ??= new FormularioRepository(_context);
            return _formularioRepository;
        }
    }

    public IRegistroProductoRepository Registros
    {
        get
        {
            _registroProductoRepository ??= new RegistroProductoRepository(_context);
            return _registroProductoRepository;
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}