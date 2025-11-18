using PedidosApp.Shared;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ApiPedidos.Tests
{
	public class ProdutosTests : IntegrationTest
	{
		[Fact]
		public async Task Deve_Criar_Produto()
		{
			await Autenticar();

			var p = new Produto()
			{
				Nome = "Produto Teste",
				Codigo = $"CF{Guid.NewGuid().ToString()[..4]}",
				Valor = 20
			};

			var response = await _client.PostAsJsonAsync("/api/Produtos", p);
			Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		}

		[Fact]
		public async Task Nao_Deve_Criar_Produto_Com_Valor_Zero()
		{
			await Autenticar();

			var p = new Produto()
			{
				Nome = "Errado",
				Codigo = $"CF{Guid.NewGuid().ToString()[..4]}",
				Valor = 0
			};

			var resp = await _client.PostAsJsonAsync("/api/Produtos", p);
			Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
		}

		[Fact]
		public async Task Deve_Atualizar_Produto()
		{
			await Autenticar();

			var p = new Produto()
			{
				Nome = "Produto 1",
				Codigo = $"CF{Guid.NewGuid().ToString()[..4]}",
				Valor = 10
			};

			var criado = await _client.PostAsJsonAsync("/api/Produtos", p);
			var corpo = await criado.Content.ReadFromJsonAsync<Produto>();

			corpo.Valor = 15;

			var resp = await _client.PutAsJsonAsync($"/api/Produtos/{corpo.Id}", corpo);
			Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
		}

		[Fact]
		public async Task Deve_Obter_Produto_Por_Id()
		{
			await Autenticar();

			var p = new Produto()
			{
				Nome = "Produto Consulta",
				Codigo = $"CF{Guid.NewGuid().ToString()[..4]}",
				Valor = 50
			};

			var criado = await _client.PostAsJsonAsync("/api/Produtos", p);
			var corpo = await criado.Content.ReadFromJsonAsync<Produto>();

			var resp = await _client.GetAsync($"/api/Produtos/{corpo.Id}");
			Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
		}

		[Fact]
		public async Task Deve_Listar_Produtos()
		{
			await Autenticar();
			var resp = await _client.GetAsync("/api/Produtos");
			Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
		}
	}
}