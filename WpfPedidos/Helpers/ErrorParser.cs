using System.Text.Json;

namespace WpfPedidos.Helpers
{
	public static class ErrorParser
	{
		public static string Parse(string json)
		{
			try
			{
				var doc = JsonDocument.Parse(json);

				if (doc.RootElement.TryGetProperty("message", out var msg))
					return msg.GetString();

				if (doc.RootElement.TryGetProperty("error", out var err))
					return err.GetString();

				if (doc.RootElement.TryGetProperty("mensagem", out var br))
					return br.GetString();
			}
			catch { }

			return json;
		}

		public static string Parse(this Exception ex)
			=> Parse(ex.Message);
	}
}
