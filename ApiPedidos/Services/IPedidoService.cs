using PedidosApp.Shared;

namespace ApiPedidos.Services
{
	public interface IProdutoService
	{
		Task<IEnumerable<Produto>> GetAllAsync();
		Task<Produto?> GetByIdAsync(int id);
		Task<Produto> CreateAsync(Produto produto);
		Task<Produto> UpdateAsync(Produto produto);
		Task<bool> DeleteAsync(int id);
	}
}
