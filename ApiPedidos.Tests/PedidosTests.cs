using PedidosApp.Shared;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ApiPedidos.Tests
{
	public class PedidosTests : IntegrationTest
	{
		private async Task<(Pessoa pessoa, Produto produto)> CriarPessoaEProdutoAsync()
		{
			// pessoa
			var pessoa = new Pessoa()
			{
				Nome = "Cliente Teste",
				CPF = "52998224725",
				Endereco = "Rua Teste"
			};
			var resp1 = await _client.PostAsJsonAsync("/api/Pessoas", pessoa);
			var pessoaCriada = await resp1.Content.ReadFromJsonAsync<Pessoa>();

			// produto
			var produto = new Produto()
			{
				Nome = "Produto Teste",
				Codigo = $"P{Guid.NewGuid().ToString()[..4]}",
				Valor = 10
			};
			var resp2 = await _client.PostAsJsonAsync("/api/Produtos", produto);
			var produtoCriado = await resp2.Content.ReadFromJsonAsync<Produto>();

			return (pessoaCriada, produtoCriado);
		}

		[Fact]
		public async Task Deve_Criar_Pedido()
		{
			await Autenticar();

			var (pessoa, produto) = await CriarPessoaEProdutoAsync();

			var pedido = new Pedido()
			{
				PessoaId = pessoa.Id,
				FormaPagamento = "dinheiro",
				Itens = new List<ItemPedido>()
				{
					new ItemPedido
					{
						ProdutoId = produto.Id,
						Quantidade = 2
					}
				}
			};

			var resp = await _client.PostAsJsonAsync("/api/Pedidos", pedido);
			Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
		}

		[Fact]
		public async Task Nao_Deve_Criar_Pedido_Sem_Itens()
		{
			await Autenticar();

			var (pessoa, _) = await CriarPessoaEProdutoAsync();

			var pedido = new Pedido()
			{
				PessoaId = pessoa.Id,
				FormaPagamento = "dinheiro",
				Itens = new List<ItemPedido>()
			};

			var resp = await _client.PostAsJsonAsync("/api/Pedidos", pedido);
			Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
		}

		[Fact]
		public async Task Nao_Deve_Criar_Pedido_Com_Produto_Inexistente()
		{
			await Autenticar();

			var (pessoa, _) = await CriarPessoaEProdutoAsync();

			var pedido = new Pedido()
			{
				PessoaId = pessoa.Id,
				FormaPagamento = "dinheiro",
				Itens = new List<ItemPedido>()
				{
					new ItemPedido
					{
						ProdutoId = 999999,
						Quantidade = 2
					}
				}
			};

			var resp = await _client.PostAsJsonAsync("/api/Pedidos", pedido);
			Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
		}

		[Fact]
		public async Task Nao_Deve_Criar_Pedido_Com_Pessoa_Inexistente()
		{
			await Autenticar();

			var pedido = new Pedido()
			{
				PessoaId = 999999,
				FormaPagamento = "dinheiro",
				Itens = new List<ItemPedido>()
				{
					new ItemPedido { ProdutoId = 1, Quantidade = 1 }
				}
			};

			var resp = await _client.PostAsJsonAsync("/api/Pedidos", pedido);
			Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
		}

		[Fact]
		public async Task Deve_Listar_Pedidos()
		{
			await Autenticar();

			var resp = await _client.GetAsync("/api/Pedidos");
			Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
		}
	}
}