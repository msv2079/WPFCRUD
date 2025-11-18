using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WpfPedidos.Helpers;

namespace WpfPedidos.Services
{
	public class ApiClientService
	{
		private readonly HttpClient _client;
		private readonly JsonSerializerOptions _jsonOptions;

		private string _token = "";

		public ApiClientService(string baseUrl)
		{
			_client = new HttpClient
			{
				BaseAddress = new Uri(baseUrl)
			};

			_jsonOptions = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
		}

		public async Task<bool> LoginAsync(string usuario, string senha)
		{
			var body = new
			{
				usuario,
				senha
			};

			var content = new StringContent(
				JsonSerializer.Serialize(body),
				Encoding.UTF8,
				"application/json"
			);

			var response = await _client.PostAsync("api/Auth/login", content);

			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(json);

			var result = JsonSerializer.Deserialize<LoginResponse>(json, _jsonOptions);

			if (result == null || string.IsNullOrWhiteSpace(result.Token))
				throw new Exception("Resposta inválida do servidor.");

			_token = result.Token;

			_client.DefaultRequestHeaders.Authorization =
				new AuthenticationHeaderValue("Bearer", _token);

			return true;
		}

		public async Task<T> GetAsync<T>(string url)
		{
			var response = await _client.GetAsync(url);
			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(json);

			return JsonSerializer.Deserialize<T>(json, _jsonOptions);
		}

		public async Task<T> PostAsync<T>(string url, object data)
		{
			var content = new StringContent(
				JsonSerializer.Serialize(data),
				Encoding.UTF8,
				"application/json"
			);

			var response = await _client.PostAsync(url, content);
			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(json);

			return JsonSerializer.Deserialize<T>(json, _jsonOptions);
		}

		public async Task<bool> PutAsync(string url, object data)
		{
			var content = new StringContent(
				JsonSerializer.Serialize(data),
				Encoding.UTF8,
				"application/json"
			);

			var response = await _client.PutAsync(url, content);
			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(json);

			return true;
		}

		public async Task<bool> DeleteAsync(string url)
		{
			var response = await _client.DeleteAsync(url);
			var json = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
				throw new Exception(json);

			return true;
		}
	}

	public class LoginResponse
	{
		public string Token { get; set; } = "";
	}
}
