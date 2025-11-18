using PedidosApp.Shared;

namespace ApiPedidos.Repositories
{
	public class PedidoRepository : BaseRepository<Pedido>, IPedidoRepository
	{
		public PedidoRepository() : base("Data/pedidos.json")
		{
		}

		public async Task<List<Pedido>> GetAllAsync()
		{
			return await LoadAsync();
		}

		public async Task<Pedido?> GetByIdAsync(int id)
		{
			var lista = await LoadAsync();
			return lista.FirstOrDefault(x => x.Id == id);
		}

		public async Task AddAsync(Pedido pedido)
		{
			var lista = await LoadAsync();

			pedido.Id = lista.Count == 0
				? 1
				: lista.Max(x => x.Id) + 1;

			lista.Add(pedido);

			await SaveAsync(lista);
		}

		public async Task UpdateAsync(Pedido pedido)
		{
			var lista = await LoadAsync();

			var index = lista.FindIndex(x => x.Id == pedido.Id);

			if (index == -1)
			{
				return;
			}

			lista[index] = pedido;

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
