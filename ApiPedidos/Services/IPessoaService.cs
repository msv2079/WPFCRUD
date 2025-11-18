using PedidosApp.Shared;

namespace ApiPedidos.Services
{
	public interface IPedidoService
	{
		Task<IEnumerable<PedidoDto>> GetAllAsync();
		Task<Pedido?> GetByIdAsync(int id);
		Task<Pedido> CreateAsync(Pedido pedido);
		Task<bool> UpdateStatusAsync(int id, string novoStatus);
	}
}