using System.Text.Json;

namespace ApiPedidos.Repositories
{
	public class BaseRepository<T>
	{
		private readonly string _filePath;
		private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

		public BaseRepository(string filePath)
		{
			_filePath = Path.Combine(AppContext.BaseDirectory, filePath);

			var dir = Path.GetDirectoryName(_filePath);
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
		}

		protected async Task<List<T>> LoadAsync()
		{
			await _semaphore.WaitAsync();

			try
			{
				if (!File.Exists(_filePath))
				{
					await File.WriteAllTextAsync(_filePath, "[]");
				}

				await using var stream = File.OpenRead(_filePath);
				var data = await JsonSerializer.DeserializeAsync<List<T>>(stream);
				return data ?? new List<T>();
			}
			finally
			{
				_semaphore.Release();
			}
		}

		protected async Task SaveAsync(List<T> data)
		{
			await _semaphore.WaitAsync();

			try
			{
				var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
				{
					WriteIndented = true
				});

				await File.WriteAllTextAsync(_filePath, json);
			}
			finally
			{
				_semaphore.Release();
			}
		}

	}
}
