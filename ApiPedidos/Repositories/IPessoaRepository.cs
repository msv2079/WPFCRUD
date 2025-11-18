using PedidosApp.Shared;

namespace ApiPedidos.Repositories
{
	public interface IPessoaRepository
	{
		Task<List<Pessoa>> GetAllAsync();
		Task<Pessoa?> GetByIdAsync(int id);
		Task AddAsync(Pessoa pessoa);
		Task UpdateAsync(Pessoa pessoa);
		Task DeleteAsync(int id);
	}
}
