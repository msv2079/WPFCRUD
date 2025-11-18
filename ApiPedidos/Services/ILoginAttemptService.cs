namespace ApiPedidos.Services
{
	public interface ILoginAttemptService
	{
		bool EstaBloqueado(string email);
		int RegistrarTentativa(string email, bool sucesso);
	}
}
