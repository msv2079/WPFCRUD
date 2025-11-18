using System.Windows;
using WpfPedidos.Services;
using WpfPedidos.ViewModel;
using PedidosApp.Shared;

namespace WpfPedidos.Views
{
	public partial class PedidosWindow : Window
	{
		private readonly PedidosViewModel _vm;

		public PedidosWindow(ApiClientService api, Pessoa pessoa)
		{
			InitializeComponent();

			_vm = new PedidosViewModel(api, pessoa);
			DataContext = _vm;

			this.Closing += PedidosWindow_Closing;
		}

		private void PedidosWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
			if (_vm.PedidoFinalizado)
				return;

			if (_vm.Itens.Count == 0)
				return;

			var result = MessageBox.Show(
				"Você tem itens adicionados. Sair sem finalizar o pedido?",
				"Confirmar saída",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning
			);

			if (result == MessageBoxResult.No)
			{
				e.Cancel = true;
			}
		}

	}
}