using System.Collections.Generic;
using System.Windows;
using PedidosApp.Shared;

namespace WpfPedidos.Views
{
	public partial class PedidoItensWindow : Window
	{
		public PedidoItensWindow(List<ItemPedidoDto> itens)
		{
			InitializeComponent();
			gridItens.ItemsSource = itens;
		}
	}
}