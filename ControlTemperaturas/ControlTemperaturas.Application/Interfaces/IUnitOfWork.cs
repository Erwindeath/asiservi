namespace ControlTemperaturas.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IFormularioRepository Formularios { get; }
    IRegistroProductoRepository Registros { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}