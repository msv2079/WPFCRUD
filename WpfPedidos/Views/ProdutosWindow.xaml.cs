using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WpfPedidos.Helpers;
using PedidosApp.Shared;
using WpfPedidos.Services;
using WpfPedidos.ViewModel;

namespace WpfPedidos.Views
{
	public partial class ProdutosWindow : Window
	{
		public ProdutosWindow(ApiClientService api)
		{
			InitializeComponent();
			DataContext = new ProdutosViewModel(api);
		}
	}
}