using Microsoft.Extensions.Caching.Memory;

namespace ApiPedidos.Services
{
	public class LoginAttemptService : ILoginAttemptService
	{
		private readonly IMemoryCache _cache;
		private readonly ILogger<LoginAttemptService> _logger;

		private const int MAX_ATTEMPTS = 3;
		private const int WINDOW_MINUTES = 5;
		private const int BLOCK_MINUTES = 30;

		public LoginAttemptService(IMemoryCache cache, ILogger<LoginAttemptService> logger)
		{
			_cache = cache;
			_logger = logger;
		}

		private string GetKey(string email) => $"login_attempts_{email}";
		private string GetBlockKey(string email) => $"login_block_{email}";

		public bool EstaBloqueado(string email)
		{
			return _cache.TryGetValue(GetBlockKey(email), out _);
		}

		public int RegistrarTentativa(string email, bool sucesso)
		{
			if (sucesso)
			{
				_cache.Remove(GetKey(email));
				return 0;
			}

			var key = GetKey(email);

			var attempts = _cache.GetOrCreate(key, entry =>
			{
				entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(WINDOW_MINUTES);
				return 0;
			});

			attempts++;

			_cache.Set(key, attempts, TimeSpan.FromMinutes(WINDOW_MINUTES));

			_logger.LogWarning($"Falha de login: {email} (tentativa {attempts})");

			if (attempts >= MAX_ATTEMPTS)
			{
				_cache.Set(GetBlockKey(email), true, TimeSpan.FromMinutes(BLOCK_MINUTES));
				_logger.LogError($"Usuário BLOQUEADO por {BLOCK_MINUTES} minutos: {email}");
			}

			return attempts;
		}
	}
}
