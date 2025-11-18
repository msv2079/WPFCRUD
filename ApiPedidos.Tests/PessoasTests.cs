using PedidosApp.Shared;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ApiPedidos.Tests
{
	public class PessoasTests : IntegrationTest
	{
		private const string CpfValido = "52998224725";

		[Fact]
		public async Task Deve_Recusar_Acesso_Sem_Token()
		{
			var response = await _client.GetAsync("/api/Pessoas");
			Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
		}

		[Fact]
		public async Task Deve_Listar_Pessoas()
		{
			await Autenticar();

			var response = await _client.GetAsync("/api/Pessoas");
			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		}

		[Fact]
		public async Task Deve_Inserir_Pessoa()
		{
			await Autenticar();

			var pessoa = new Pessoa()
			{
				Nome = "Fulano Teste",
				CPF = CpfValido,
				Endereco = "Rua XPTO"
			};

			var response = await _client.PostAsJsonAsync("/api/Pessoas", pessoa);
			Assert.Equal(HttpStatusCode.Created, response.StatusCode);
		}

		[Fact]
		public async Task Nao_Deve_Inserir_Pessoa_Com_CPF_Invalido()
		{
			await Autenticar();

			var pessoa = new Pessoa()
			{
				Nome = "Errado",
				CPF = "11111111111",
				Endereco = "Rua Teste"
			};

			var response = await _client.PostAsJsonAsync("/api/Pessoas", pessoa);
			Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		}

		[Fact]
		public async Task Deve_Atualizar_Pessoa()
		{
			await Autenticar();

			var pessoa = new Pessoa()
			{
				Nome = "Fulano",
				CPF = CpfValido,
				Endereco = "Rua 1"
			};

			var criado = await _client.PostAsJsonAsync("/api/Pessoas", pessoa);
			var corpo = await criado.Content.ReadFromJsonAsync<Pessoa>();

			corpo.Endereco = "Rua 2";

			var resposta = await _client.PutAsJsonAsync($"/api/Pessoas/{corpo.Id}", corpo);
			Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
		}

		[Fact]
		public async Task Deve_Deletar_Pessoa_Sem_Pedidos()
		{
			await Autenticar();

			var pessoa = new Pessoa()
			{
				Nome = "Fulano",
				CPF = CpfValido,
				Endereco = "Rua XPTO"
			};

			var criado = await _client.PostAsJsonAsync("/api/Pessoas", pessoa);
			var corpo = await criado.Content.ReadFromJsonAsync<Pessoa>();

			var resp = await _client.DeleteAsync($"/api/Pessoas/{corpo.Id}");
			Assert.Equal(HttpStatusCode.NoContent, resp.StatusCode);
		}
	}
}