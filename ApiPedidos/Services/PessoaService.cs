using PedidosApp.Shared;
using ApiPedidos.Repositories;

namespace ApiPedidos.Services
{
	public class PessoaService : IPessoaService
	{
		private readonly IPessoaRepository _repo;
		private readonly IPedidoRepository _pedidoRepo;

		public PessoaService(IPessoaRepository repo, IPedidoRepository pedidoRepo)
		{
			_repo = repo;
			_pedidoRepo = pedidoRepo;
		}

		public async Task<IEnumerable<Pessoa>> GetAllAsync()
		{
			return await _repo.GetAllAsync();
		}

		public async Task<Pessoa?> GetByIdAsync(int id)
		{
			return await _repo.GetByIdAsync(id);
		}

		public async Task<Pessoa> CreateAsync(Pessoa pessoa)
		{
			if (string.IsNullOrWhiteSpace(pessoa.Nome))
			{
				throw new Exception("Nome é obrigatório.");
			}

			if (string.IsNullOrWhiteSpace(pessoa.CPF) || !ValidarCpf(pessoa.CPF))
			{
				throw new Exception("CPF inválido.");
			}

			await _repo.AddAsync(pessoa);
			return pessoa;
		}

		public async Task<Pessoa> UpdateAsync(Pessoa pessoa)
		{
			if (string.IsNullOrWhiteSpace(pessoa.Nome))
			{
				throw new Exception("Nome é obrigatório.");
			}

			if (string.IsNullOrWhiteSpace(pessoa.CPF) || !ValidarCpf(pessoa.CPF))
			{
				throw new Exception("CPF inválido.");
			}

			await _repo.UpdateAsync(pessoa);
			return pessoa;
		}

		public async Task<bool> DeleteAsync(int id)
		{
			var pedidos = await _pedidoRepo.GetAllAsync();

			bool temPedidos = pedidos.Any(p => p.PessoaId == id);

			if (temPedidos)
			{
				throw new Exception("Não é possível excluir a pessoa, pois existem pedidos associados.");
			}

			await _repo.DeleteAsync(id);
			return true;
		}

		private bool ValidarCpf(string cpf)
		{
			cpf = new string(cpf.Where(char.IsDigit).ToArray());

			if (cpf.Length != 11)
			{
				return false;
			}

			if (cpf.All(c => c == cpf[0]))
			{
				return false;
			}

			int[] mult1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
			int[] mult2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

			string tempCpf = cpf.Substring(0, 9);
			int soma = 0;

			for (int i = 0; i < 9; i++)
			{
				soma += int.Parse(tempCpf[i].ToString()) * mult1[i];
			}

			int resto = soma % 11;
			int dig1 = resto < 2 ? 0 : 11 - resto;

			tempCpf += dig1;

			soma = 0;

			for (int i = 0; i < 10; i++)
			{
				soma += int.Parse(tempCpf[i].ToString()) * mult2[i];
			}

			resto = soma % 11;
			int dig2 = resto < 2 ? 0 : 11 - resto;

			return cpf.EndsWith($"{dig1}{dig2}");
		}
	}
}
