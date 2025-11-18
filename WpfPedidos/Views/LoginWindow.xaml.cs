using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfPedidos.ViewModels;

namespace WpfPedidos.Views
{
	public partial class LoginWindow : Window
	{
		public LoginWindow()
		{
			InitializeComponent();
			DataContext = new LoginViewModel();
		}

		private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
		{
			if (DataContext is LoginViewModel vm && sender is PasswordBox pb)
			{
				vm.Senha = pb.Password;

				CommandManager.InvalidateRequerySuggested();

				lblSenhaPlaceholder.Visibility =
					string.IsNullOrEmpty(pb.Password)
						? Visibility.Visible
						: Visibility.Collapsed;
			}
		}

		private void Window_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter && DataContext is LoginViewModel vm)
			{
				if (vm.EntrarCommand.CanExecute(null))
					vm.EntrarCommand.Execute(null);
			}
		}
	}
}
