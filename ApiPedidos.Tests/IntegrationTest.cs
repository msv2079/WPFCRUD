using ApiPedidos.Tests.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ApiPedidos.Tests
{
	public class IntegrationTest
	{
		protected readonly HttpClient _client;

		public IntegrationTest()
		{
			var appFactory = new WebApplicationFactory<Program>()
				.WithWebHostBuilder(builder =>
				{
					builder.ConfigureAppConfiguration((context, configBuilder) =>
					{
						var settings = new Dictionary<string, string>
						{
							["Usuario:Email"] = "msv2079@gmail.com",
							["Usuario:SenhaBase"] = "123456",
							["Jwt:Key"] = "a9$F!xQ2@Wm7#Rz8*Lp3&Vt6^Bg1!Kq5$Ns4?Hj9%Uy0@Md2#Xe7^Tf8&Pr6$Zw1!Bn3^",
							["Jwt:Issuer"] = "ApiPedidos",
							["Jwt:Audience"] = "ApiPedidos"
						};

						configBuilder.AddInMemoryCollection(settings);
					});
				});

			_client = appFactory.CreateClient();
		}

		protected async Task<string> ObterTokenAsync()
		{
			var hoje = DateTime.Now.ToString("yyyyMMdd");
			var senha = "123456" + hoje;

			var body = new
			{
				usuario = "msv2079@gmail.com",
				senha = senha
			};

			var response = await _client.PostAsJsonAsync("/api/Auth/login", body);

			response.EnsureSuccessStatusCode();

			var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

			return result.token;
		}

		protected async Task Autenticar()
		{
			var token = await ObterTokenAsync();

			_client.DefaultRequestHeaders.Authorization =
				new AuthenticationHeaderValue("Bearer", token);
		}
	}
}
