using PedidosApp.Shared;
using ApiPedidos.Repositories;

namespace ApiPedidos.Services
{
	public class ProdutoService : IProdutoService
	{
		private readonly IProdutoRepository _repo;
		private readonly IPedidoRepository _pedidoRepo;

		public ProdutoService(IProdutoRepository repo, IPedidoRepository pedidoRepo)
		{
			_repo = repo;
			_pedidoRepo = pedidoRepo;
		}

		public async Task<IEnumerable<Produto>> GetAllAsync()
		{
			return await _repo.GetAllAsync();
		}

		public async Task<Produto?> GetByIdAsync(int id)
		{
			return await _repo.GetByIdAsync(id);
		}

		public async Task<Produto> CreateAsync(Produto produto)
		{
			if (string.IsNullOrWhiteSpace(produto.Nome))
			{
				throw new Exception("Nome é obrigatório.");
			}

			if (string.IsNullOrWhiteSpace(produto.Codigo))
			{
				throw new Exception("Código é obrigatório.");
			}

			if (produto.Valor <= 0)
			{
				throw new Exception("Valor deve ser maior que zero.");
			}

			await _repo.AddAsync(produto);
			return produto;
		}

		public async Task<Produto> UpdateAsync(Produto produto)
		{
			if (string.IsNullOrWhiteSpace(produto.Nome))
			{
				throw new Exception("Nome é obrigatório.");
			}

			if (string.IsNullOrWhiteSpace(produto.Codigo))
			{
				throw new Exception("Código é obrigatório.");
			}

			if (produto.Valor <= 0)
			{
				throw new Exception("Valor deve ser maior que zero.");
			}

			await _repo.UpdateAsync(produto);
			return produto;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var pedidos = await _pedidoRepo.GetAllAsync();

			bool usado = pedidos.Any(p => p.Itens.Any(i => i.ProdutoId == id));

			if (usado)
			{
				throw new Exception("Não é possível excluir o produto, ele está vinculado a um pedido.");
			}

			await _repo.DeleteAsync(id);
			return true;
		}
	}
}
