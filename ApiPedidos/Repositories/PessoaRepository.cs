using PedidosApp.Shared;

namespace ApiPedidos.Repositories
{
	public class PessoaRepository : BaseRepository<Pessoa>, IPessoaRepository
	{
		public PessoaRepository() : base("Data/pessoas.json")
		{
		}

		public async Task<List<Pessoa>> GetAllAsync()
		{
			return await LoadAsync();
		}

		public async Task<Pessoa?> GetByIdAsync(int id)
		{
			var lista = await LoadAsync();
			return lista.FirstOrDefault(x => x.Id == id);
		}

		public async Task AddAsync(Pessoa pessoa)
		{
			var lista = await LoadAsync();

			pessoa.Id = lista.Count == 0
				? 1
				: lista.Max(x => x.Id) + 1;

			lista.Add(pessoa);

			await SaveAsync(lista);
		}

		public async Task UpdateAsync(Pessoa pessoa)
		{
			var lista = await LoadAsync();

			var index = lista.FindIndex(x => x.Id == pessoa.Id);

			if (index == -1)
			{
				return;
			}

			lista[index] = pessoa;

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
