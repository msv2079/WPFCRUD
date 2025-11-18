using PedidosApp.Shared;

namespace ApiPedidos.Repositories
{
	public class ProdutoRepository : BaseRepository<Produto>, IProdutoRepository
	{
		public ProdutoRepository() : base("Data/produtos.json")
		{
		}

		public async Task<List<Produto>> GetAllAsync()
		{
			return await LoadAsync();
		}

		public async Task<Produto?> GetByIdAsync(int id)
		{
			var lista = await LoadAsync();
			return lista.FirstOrDefault(x => x.Id == id);
		}

		public async Task AddAsync(Produto produto)
		{
			var lista = await LoadAsync();

			produto.Id = lista.Count == 0
				? 1
				: lista.Max(x => x.Id) + 1;

			lista.Add(produto);

			await SaveAsync(lista);
		}

		public async Task UpdateAsync(Produto produto)
		{
			var lista = await LoadAsync();

			var index = lista.FindIndex(x => x.Id == produto.Id);

			if (index == -1)
			{
				return;
			}

			lista[index] = produto;

			await SaveAsync(lista);
		}

		public async Task DeleteAsync(int id)
		{
			var lista = await LoadAsync();

			var item = lista.FirstOrDefault(x => x.Id == id);

			if (item == null)
			{
				return;
			}

			lista.Remove(item);

			await SaveAsync(lista);
		}
	}
}
