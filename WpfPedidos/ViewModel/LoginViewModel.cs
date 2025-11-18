using System;
using System.Configuration;
using System.Windows;
using System.Windows.Input;
using WpfPedidos.Helpers;
using WpfPedidos.Services;
using WpfPedidos.Views;

namespace WpfPedidos.ViewModels
{
	public class LoginViewModel : BaseViewModel
	{
		private readonly ApiClientService _api;

		public LoginViewModel()
		{
			string url = ConfigurationManager.AppSettings["ApiUrl"];
			_api = new ApiClientService(url);

			EntrarCommand = new RelayCommand(async _ =>
			{
				try
				{
					bool ok = await _api.LoginAsync(Usuario, Senha);

					if (!ok)
					{
						MessageBox.Show("Usuário ou senha inválidos!");
						return;
					}

					var main = new MainWindow(_api);
					main.Show();

					Application.Current.Windows[0].Close();
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Parse());
				}

			}, _ => PodeEntrar);
		}

		private string _usuario = "";
		public string Usuario
		{
			get => _usuario;
			set
			{
				if (SetField(ref _usuario, value))
					CommandManager.InvalidateRequerySuggested();
			}
		}

		private string _senha = "";
		public string Senha
		{
			get => _senha;
			set
			{
				if (SetField(ref _senha, value))
					CommandManager.InvalidateRequerySuggested();
			}
		}

		public ICommand EntrarCommand { get; }

		private bool PodeEntrar =>
			!string.IsNullOrWhiteSpace(Usuario) &&
			!string.IsNullOrWhiteSpace(Senha);
	}
}
