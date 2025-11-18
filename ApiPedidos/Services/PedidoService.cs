using PedidosApp.Shared;
using ApiPedidos.Repositories;

namespace ApiPedidos.Services
{
	public class PedidoService : IPedidoService
	{
		private readonly IPedidoRepository _repo;
		private readonly IPessoaRepository _pessoaRepo;
		private readonly IProdutoRepository _produtoRepo;

		public PedidoService(
			IPedidoRepository repo,
			IPessoaRepository pessoaRepo,
			IProdutoRepository produtoRepo)
		{
			_repo = repo;
			_pessoaRepo = pessoaRepo;
			_produtoRepo = produtoRepo;
		}

		public async Task<IEnumerable<PedidoDto>> GetAllAsync()
		{
			var pedidos = await _repo.GetAllAsync();
			var pessoas = await _pessoaRepo.GetAllAsync();
			var produtos = await _produtoRepo.GetAllAsync();

			var lista = new List<PedidoDto>();

			foreach (var p in pedidos)
			{
				var pessoa = pessoas.First(x => x.Id == p.PessoaId);

				var dto = new PedidoDto
				{
					Id = p.Id,
					PessoaId = pessoa.Id,
					NomePessoa = pessoa.Nome,
					DataVenda = p.DataVenda,
					ValorTotal = p.ValorTotal,
					FormaPagamento = p.FormaPagamento,
					Status = p.Status,
					Itens = new List<ItemPedidoDto>()
				};

				foreach (var item in p.Itens)
				{
					var produto = produtos.First(x => x.Id == item.ProdutoId);

					dto.Itens.Add(new ItemPedidoDto
					{
						ProdutoId = produto.Id,
						NomeProduto = produto.Nome,
						Quantidade = item.Quantidade,
						ValorUnitario = produto.Valor,
						TotalItem = produto.Valor * item.Quantidade
					});
				}

				lista.Add(dto);
			}

			return lista;
		}

		public async Task<Pedido?> GetByIdAsync(int id)
		{
			return await _repo.GetByIdAsync(id);
		}

		public async Task<Pedido> CreateAsync(Pedido pedido)
		{
			var pessoa = await _pessoaRepo.GetByIdAsync(pedido.PessoaId);

			if (pessoa == null)
			{
				throw new Exception("Pessoa inválida.");
			}

			if (pedido.Itens == null || pedido.Itens.Count == 0)
			{
				throw new Exception("Pedido sem itens.");
			}

			if (string.IsNullOrWhiteSpace(pedido.FormaPagamento))
			{
				throw new Exception("Forma de pagamento obrigatória.");
			}

			decimal total = 0;

			foreach (var item in pedido.Itens)
			{
				var prod = await _produtoRepo.GetByIdAsync(item.ProdutoId);

				if (prod == null)
				{
					throw new Exception("Produto inválido.");
				}

				if (item.Quantidade <= 0)
				{
					throw new Exception("Quantidade deve ser maior que zero.");
				}

				total += prod.Valor * item.Quantidade;
			}

			pedido.ValorTotal = total;
			pedido.DataVenda = DateTime.Now;
			pedido.Status = "Pendente";

			await _repo.AddAsync(pedido);

			return pedido;
		}

		public async Task<bool> UpdateStatusAsync(int id, string novoStatus)
		{
			var pedido = await _repo.GetByIdAsync(id);

			if (pedido == null)
			{
				throw new Exception("Pedido não encontrado.");
			}

			var bloqueados = new[] { "Pago" };

			if (bloqueados.Contains(pedido.Status))
			{
				throw new Exception("Pedido já finalizado. Não pode alterar.");
			}

			pedido.Status = novoStatus;

			await _repo.UpdateAsync(pedido);

			return true;
		}
	}
}
