using System.Windows;
using WpfPedidos.Services;
using WpfPedidos.ViewModel;

namespace WpfPedidos.Views
{
	public partial class PedidosListWindow : Window
	{
		public PedidosListWindow(ApiClientService api)
		{
			InitializeComponent();
			DataContext = new PedidosListViewModel(api);
		}
	}
}