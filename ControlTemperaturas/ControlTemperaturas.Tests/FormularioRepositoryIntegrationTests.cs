// ControlTemperaturas.Tests/FormularioRepositoryIntegrationTests.cs
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ControlTemperaturas.Infrastructure.Data;
using ControlTemperaturas.Infrastructure.Repositories;
using ControlTemperaturas.Domain.Entities;

namespace ControlTemperaturas.Tests;

public class FormularioRepositoryIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly FormularioRepository _repository;

    public FormularioRepositoryIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new FormularioRepository(_context);
    }

    [Fact]
    public async Task AddAsync_DebeAgregarFormularioCorrectamente()
    {
      
        var formulario = new FormularioControl
        {
            Destino = "PLANTA TEST",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };

        await _repository.AddAsync(formulario);
        await _context.SaveChangesAsync();

        var formularioGuardado = await _context.FormulariosControl.FirstOrDefaultAsync();
        formularioGuardado.Should().NotBeNull();
        formularioGuardado!.Destino.Should().Be("PLANTA TEST");
    }

    [Fact]
    public async Task GetByIdAsync_DebeRetornarFormularioConRegistros()
    {
        var formulario = new FormularioControl
        {
            Destino = "PLANTA A",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now,
            Registros = new List<RegistroProducto>
            {
                new RegistroProducto
                {
                    NumeroCoche = 1,
                    CodigoProducto = "PROD-001",
                    HoraInicioDescongelado = new TimeSpan(8, 0, 0),
                    TemperaturaProducto = -18.5m,
                    FechaCreacion = DateTime.Now
                }
            }
        };

        _context.FormulariosControl.Add(formulario);
        await _context.SaveChangesAsync();

        var resultado = await _repository.GetByIdAsync(formulario.Id);

        resultado.Should().NotBeNull();
        resultado!.Registros.Should().HaveCount(1);
        resultado.Registros.First().CodigoProducto.Should().Be("PROD-001");
    }

    [Fact]
    public async Task GetAllAsync_DebeFiltrarPorFechas()
    {
        var hoy = DateTime.Today;
        var ayer = hoy.AddDays(-1);

        _context.FormulariosControl.AddRange(
            new FormularioControl
            {
                Destino = "PLANTA A",
                FechaDescongelacion = hoy,
                FechaProduccion = hoy,
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            },
            new FormularioControl
            {
                Destino = "PLANTA B",
                FechaDescongelacion = ayer,
                FechaProduccion = ayer,
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            }
        );
        await _context.SaveChangesAsync();

        var resultado = await _repository.GetAllAsync(hoy, hoy, null);

        resultado.Should().HaveCount(1);
        resultado.First().FechaProduccion.Should().Be(hoy);
    }

    [Fact]
    public async Task GetAllAsync_DebeFiltrarPorDestino()
    {
        _context.FormulariosControl.AddRange(
            new FormularioControl
            {
                Destino = "PLANTA A",
                FechaDescongelacion = DateTime.Today,
                FechaProduccion = DateTime.Today,
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            },
            new FormularioControl
            {
                Destino = "PLANTA B",
                FechaDescongelacion = DateTime.Today,
                FechaProduccion = DateTime.Today,
                FechaCreacion = DateTime.Now,
                FechaActualizacion = DateTime.Now
            }
        );
        await _context.SaveChangesAsync();

        var resultado = await _repository.GetAllAsync(null, null, "PLANTA A");

        resultado.Should().HaveCount(1);
        resultado.First().Destino.Should().Be("PLANTA A");
    }

    [Fact]
    public async Task DeleteAsync_DebeEliminarFormulario()
    {
        var formulario = new FormularioControl
        {
            Destino = "PLANTA TEST",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };

        _context.FormulariosControl.Add(formulario);
        await _context.SaveChangesAsync();

        await _repository.DeleteAsync(formulario.Id);
        await _context.SaveChangesAsync();

        var formularioEliminado = await _context.FormulariosControl.FindAsync(formulario.Id);
        formularioEliminado.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}