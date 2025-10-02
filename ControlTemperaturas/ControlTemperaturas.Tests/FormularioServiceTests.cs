using Xunit;
using Moq;
using FluentAssertions;
using ControlTemperaturas.Application.Services;
using ControlTemperaturas.Application.Interfaces;
using ControlTemperaturas.Application.DTOs;
using ControlTemperaturas.Domain.Entities;

namespace ControlTemperaturas.Tests;

public class FormularioServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IFormularioRepository> _formularioRepositoryMock;
    private readonly Mock<IRegistroProductoRepository> _registroRepositoryMock;
    private readonly FormularioService _service;

    public FormularioServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _formularioRepositoryMock = new Mock<IFormularioRepository>();
        _registroRepositoryMock = new Mock<IRegistroProductoRepository>();

        _unitOfWorkMock.Setup(u => u.Formularios).Returns(_formularioRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Registros).Returns(_registroRepositoryMock.Object);

        _service = new FormularioService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CrearFormularioAsync_DebeCrearFormularioExitosamente()
    {
        var request = new CrearFormularioRequest
        {
            Destino = "PLANTA A",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            Registros = new List<CrearRegistroProductoRequest>
            {
                new CrearRegistroProductoRequest
                {
                    NumeroCoche = 1,
                    CodigoProducto = "PROD-001",
                    HoraInicioDescongelado = new TimeSpan(8, 0, 0),
                    TemperaturaProducto = -18.5m
                }
            }
        };

        var formularioCreado = new FormularioControl
        {
            Id = 1,
            Destino = request.Destino,
            FechaDescongelacion = request.FechaDescongelacion,
            FechaProduccion = request.FechaProduccion,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };

        _formularioRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<FormularioControl>()))
            .ReturnsAsync(formularioCreado);

        _formularioRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(formularioCreado);

        _registroRepositoryMock
            .Setup(r => r.GetByFormularioIdAsync(1))
            .ReturnsAsync(new List<RegistroProducto>
            {
                new RegistroProducto
                {
                    Id = 1,
                    FormularioId = 1,
                    NumeroCoche = 1,
                    CodigoProducto = "PROD-001",
                    HoraInicioDescongelado = new TimeSpan(8, 0, 0),
                    TemperaturaProducto = -18.5m
                }
            });

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);

        var result = await _service.CrearFormularioAsync(request);

        result.Should().NotBeNull();
        result.Destino.Should().Be(request.Destino);
        result.Registros.Should().HaveCount(1);
        
        _formularioRepositoryMock.Verify(r => r.AddAsync(It.IsAny<FormularioControl>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.AtLeastOnce);
        _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task ObtenerFormularioPorIdAsync_DebeRetornarFormulario_CuandoExiste()
    {
        var formulario = new FormularioControl
        {
            Id = 1,
            Destino = "PLANTA A",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            RealizadoPor = "Juan Pérez",
            RevisadoPor = "María García",
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };

        var registros = new List<RegistroProducto>
        {
            new RegistroProducto
            {
                Id = 1,
                FormularioId = 1,
                NumeroCoche = 1,
                CodigoProducto = "PROD-001",
                HoraInicioDescongelado = new TimeSpan(8, 0, 0),
                TemperaturaProducto = -18.5m
            }
        };

        _formularioRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(formulario);
        _registroRepositoryMock.Setup(r => r.GetByFormularioIdAsync(1)).ReturnsAsync(registros);

        var result = await _service.ObtenerFormularioPorIdAsync(1);

        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Destino.Should().Be("PLANTA A");
        result.Registros.Should().HaveCount(1);
    }

    [Fact]
    public async Task ObtenerFormularioPorIdAsync_DebeRetornarNull_CuandoNoExiste()
    {
        _formularioRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((FormularioControl?)null);

        var result = await _service.ObtenerFormularioPorIdAsync(999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task EliminarFormularioAsync_DebeLanzarExcepcion_CuandoNoExiste()
    {
        _formularioRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((FormularioControl?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _service.EliminarFormularioAsync(999));
    }

    [Fact]
    public async Task ActualizarFormularioAsync_DebeActualizarExitosamente()
    {
        var formularioExistente = new FormularioControl
        {
            Id = 1,
            Destino = "PLANTA A",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            FechaCreacion = DateTime.Now,
            FechaActualizacion = DateTime.Now
        };

        var request = new ActualizarFormularioRequest
        {
            Destino = "PLANTA B",
            FechaDescongelacion = DateTime.Today,
            FechaProduccion = DateTime.Today,
            RealizadoPor = "Carlos López",
            RevisadoPor = "Ana Martínez",
            Registros = new List<ActualizarRegistroProductoRequest>
            {
                new ActualizarRegistroProductoRequest
                {
                    NumeroCoche = 2,
                    CodigoProducto = "PROD-002",
                    HoraInicioDescongelado = new TimeSpan(9, 0, 0),
                    TemperaturaProducto = -19.0m
                }
            }
        };

        _formularioRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(formularioExistente);
        _registroRepositoryMock.Setup(r => r.GetByFormularioIdAsync(1))
            .ReturnsAsync(new List<RegistroProducto>
            {
                new RegistroProducto
                {
                    Id = 1,
                    FormularioId = 1,
                    NumeroCoche = 2,
                    CodigoProducto = "PROD-002",
                    HoraInicioDescongelado = new TimeSpan(9, 0, 0),
                    TemperaturaProducto = -19.0m
                }
            });

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);
        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.CommitAsync()).Returns(Task.CompletedTask);

        var result = await _service.ActualizarFormularioAsync(1, request);

        result.Should().NotBeNull();
        result.Destino.Should().Be("PLANTA B");
        result.RealizadoPor.Should().Be("Carlos López");
        
        _formularioRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<FormularioControl>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
    }
}