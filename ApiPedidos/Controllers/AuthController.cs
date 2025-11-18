using ApiPedidos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PedidosApp.Shared;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
	private readonly IConfiguration _config;
	private readonly ILoginAttemptService _loginAttempts;

	public AuthController(IConfiguration config, ILoginAttemptService loginAttempts)
	{
		_config = config;
		_loginAttempts = loginAttempts;
	}

	[HttpPost("login")]
	public IActionResult Login([FromBody] LoginDto login)
	{
		if (login == null)
		{
			return BadRequest(new { message = "Payload inválido." });
		}

		var usuarioConfig = _config["Usuario:Email"];
		var senhaBase = _config["Usuario:SenhaBase"];

		if (string.IsNullOrWhiteSpace(usuarioConfig) || string.IsNullOrWhiteSpace(senhaBase))
		{
			return BadRequest(new { message = "Configuração de login ausente no appsettings." });
		}

		if (_loginAttempts.EstaBloqueado(login.Usuario))
		{
			return Unauthorized(new { message = "Usuário temporariamente bloqueado. Tente novamente mais tarde." });
		}

		var senhaCorreta = senhaBase + DateTime.Now.ToString("yyyyMMdd");

		if (login.Usuario == usuarioConfig && login.Senha == senhaCorreta)
		{
			// reset tentativas
			_loginAttempts.RegistrarTentativa(login.Usuario, sucesso: true);

			var token = GerarToken();
			return Ok(new { token });
		}

		var tentativas = _loginAttempts.RegistrarTentativa(login.Usuario, sucesso: false);

		if (tentativas >= 3)
		{
			return Unauthorized(new { message = "Muitas tentativas inválidas. Usuário bloqueado por 30 minutos." });
		}

		return Unauthorized(new { message = $"Login inválido. Tentativa {tentativas}/3." });
	}

	private string GerarToken()
	{
		var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

		var creds = new SigningCredentials(
			new SymmetricSecurityKey(key),
			SecurityAlgorithms.HmacSha256
		);

		var token = new JwtSecurityToken(
			issuer: _config["Jwt:Issuer"],
			audience: _config["Jwt:Audience"],
			claims: new List<Claim>(),
			expires: DateTime.UtcNow.AddHours(2),
			signingCredentials: creds
		);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}
