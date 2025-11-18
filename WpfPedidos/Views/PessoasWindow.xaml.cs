using System.Windows;
using WpfPedidos.Services;
using WpfPedidos.ViewModel;

namespace WpfPedidos.Views
{
	public partial class PessoasWindow : Window
	{
		public PessoasWindow(ApiClientService api)
		{
			InitializeComponent();
			DataContext = new PessoasViewModel(api);
		}
	}
}