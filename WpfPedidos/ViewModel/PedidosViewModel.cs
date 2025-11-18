using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfPedidos.Helpers;
using PedidosApp.Shared;
using WpfPedidos.Services;

namespace WpfPedidos.ViewModel
{
	public class PedidosViewModel : BaseViewModel
	{
		private readonly ApiClientService _api;
		public bool PedidoFinalizado { get; private set; }

		public PedidosViewModel(ApiClientService api, Pessoa pessoa)
		{
			_api = api;
			Pessoa = pessoa;

			AdicionarItemCommand = new RelayCommand(_ => AdicionarItem());
			CancelarItemCommand = new RelayCommand(_ => CancelarItem());
			SalvarItemCommand = new RelayCommand(_ => SalvarItem());
			FinalizarPedidoCommand = new RelayCommand(async _ => await FinalizarPedido());

			_ = CarregarProdutos();
		}

		public Pessoa Pessoa { get; }

		public List<ProdutoDto> Produtos { get; set; }
		public Produto ProdutoSelecionado { get; set; }

		public ObservableCollection<ItemPedidoDto> Itens { get; set; } = new();
		public ItemPedidoDto ItemSelecionado { get; set; }

		public string Quantidade { get; set; }

		private bool _painelAberto;
		public bool PainelAberto
		{
			get => _painelAberto;
			set { _painelAberto = value; OnPropertyChanged(); }
		}

		public List<string> Pagamentos { get; set; } = new() { "Dinheiro", "Cartão", "Boleto" };
		public string PagamentoSelecionado { get; set; } = "Dinheiro";

		public ICommand AdicionarItemCommand { get; }
		public ICommand CancelarItemCommand { get; }
		public ICommand SalvarItemCommand { get; }
		public ICommand FinalizarPedidoCommand { get; }

		private async Task CarregarProdutos()
		{
			try
			{
				Produtos = await _api.GetAsync<List<ProdutoDto>>("api/Produtos");
				OnPropertyChanged(nameof(Produtos));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}

		private void AdicionarItem()
		{
			PainelAberto = true;
			Quantidade = "";
			ProdutoSelecionado = null;
			OnPropertyChanged(nameof(Quantidade));
			OnPropertyChanged(nameof(ProdutoSelecionado));
		}

		private void CancelarItem()
		{
			PainelAberto = false;
			Quantidade = "";
			OnPropertyChanged(nameof(Quantidade));
		}

		private void SalvarItem()
		{
			try
			{
				if (ProdutoSelecionado == null)
				{
					throw new Exception("Selecione um produto.");
				}

				if (!int.TryParse(Quantidade, out int qtd) || qtd <= 0)
				{
					throw new Exception("Quantidade inválida.");
				}

				var item = new ItemPedidoDto
				{
					ProdutoId = ProdutoSelecionado.Id,
					NomeProduto = ProdutoSelecionado.Nome,
					Quantidade = qtd,
					ValorUnitario = ProdutoSelecionado.Valor,
					TotalItem = ProdutoSelecionado.Valor * qtd
				};

				Itens.Add(item);

				PainelAberto = false;
				Quantidade = "";
				OnPropertyChanged(nameof(Quantidade));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}

		private async Task FinalizarPedido()
		{
			try
			{
				if (Itens.Count == 0)
				{
					throw new Exception("Nenhum item no pedido.");
				}

				var pedido = new Pedido
				{
					PessoaId = Pessoa.Id,
					DataVenda = DateTime.Now,
					Status = "Pendente",
					FormaPagamento = PagamentoSelecionado,
					Itens = Itens.Select(x => new ItemPedido
					{
						ProdutoId = x.ProdutoId,
						Quantidade = x.Quantidade
					}).ToList()
				};

				await _api.PostAsync<Pedido>("api/Pedidos", pedido);

				PedidoFinalizado = true;

				MessageBox.Show("Pedido finalizado com sucesso.");

				Application.Current.Windows
					.OfType<Window>()
					.FirstOrDefault(w => w.DataContext == this)
					?.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}
	}
}