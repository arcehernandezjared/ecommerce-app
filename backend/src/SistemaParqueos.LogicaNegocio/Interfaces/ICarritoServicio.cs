using SistemaParqueos.Dominio.DTOs.Carrito;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface ICarritoServicio
{
    Task<CarritoDto> ObtenerAsync(int clienteId);
    Task<CarritoDto> AgregarItemAsync(int clienteId, CarritoAgregarItemDto dto);
    Task<CarritoDto> ActualizarItemAsync(int clienteId, int carritoItemId, CarritoActualizarItemDto dto);
    Task<CarritoDto> EliminarItemAsync(int clienteId, int carritoItemId);
    Task<CarritoDto> VaciarAsync(int clienteId);
}
