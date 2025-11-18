using System.Windows;
using WpfPedidos.Services;

namespace WpfPedidos.Views
{
	public partial class MainWindow : Window
	{
		private readonly ApiClientService _api;

		public MainWindow(ApiClientService api)
		{
			InitializeComponent();
			_api = api;
		}

		private void AbrirPessoas_Click(object sender, RoutedEventArgs e)
		{
			var tela = new PessoasWindow(_api);
			tela.ShowDialog();
		}

		private void AbrirProdutos_Click(object sender, RoutedEventArgs e)
		{
			var tela = new ProdutosWindow(_api);
			tela.ShowDialog();
		}

		private void AbrirPedidos_Click(object sender, RoutedEventArgs e)
		{
			var tela = new PedidosListWindow(_api);
			tela.ShowDialog();
		}
	}
}