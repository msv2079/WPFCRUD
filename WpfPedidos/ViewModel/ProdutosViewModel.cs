using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfPedidos.Helpers;
using PedidosApp.Shared;
using WpfPedidos.Services;

namespace WpfPedidos.ViewModel
{
	public class ProdutosViewModel : BaseViewModel
	{
		private readonly ApiClientService _api;

		public ProdutosViewModel(ApiClientService api)
		{
			_api = api;

			PesquisarCommand = new RelayCommand(async _ => await Pesquisar());
			IncluirCommand = new RelayCommand(_ => Incluir());
			EditarCommand = new RelayCommand(_ => Editar(), _ => ProdutoSelecionado != null);
			ExcluirCommand = new RelayCommand(async _ => await Excluir(), _ => ProdutoSelecionado != null);
			SalvarCommand = new RelayCommand(async _ => await Salvar());
			CancelarCommand = new RelayCommand(_ => Cancelar());

			_ = CarregarProdutos();
		}

		private List<Produto> _produtos;
		public List<Produto> Produtos
		{
			get => _produtos;
			set => SetField(ref _produtos, value);
		}

		private Produto _produtoSelecionado;
		public Produto ProdutoSelecionado
		{
			get => _produtoSelecionado;
			set
			{
				SetField(ref _produtoSelecionado, value);
				CommandManager.InvalidateRequerySuggested();
			}
		}

		// painel aberto?
		private bool _editando;
		public bool Editando
		{
			get => _editando;
			set => SetField(ref _editando, value);
		}

		// Filtros
		public string FiltroNome { get; set; }
		public string FiltroCodigo { get; set; }
		public string FiltroValorMin { get; set; }
		public string FiltroValorMax { get; set; }

		public string Nome { get; set; }
		public string Codigo { get; set; }
		public string Valor { get; set; }

		public ICommand PesquisarCommand { get; }
		public ICommand IncluirCommand { get; }
		public ICommand EditarCommand { get; }
		public ICommand ExcluirCommand { get; }
		public ICommand SalvarCommand { get; }
		public ICommand CancelarCommand { get; }

		private async Task CarregarProdutos()
		{
			Produtos = await _api.GetAsync<List<Produto>>("api/Produtos");
		}

		private async Task Pesquisar()
		{
			var lista = await _api.GetAsync<List<Produto>>("api/Produtos");

			if (!string.IsNullOrWhiteSpace(FiltroNome))
				lista = lista.Where(x => x.Nome.Contains(FiltroNome, StringComparison.OrdinalIgnoreCase)).ToList();

			if (!string.IsNullOrWhiteSpace(FiltroCodigo))
				lista = lista.Where(x => x.Codigo.Contains(FiltroCodigo)).ToList();

			if (decimal.TryParse(FiltroValorMin, out var min))
				lista = lista.Where(x => x.Valor >= min).ToList();

			if (decimal.TryParse(FiltroValorMax, out var max))
				lista = lista.Where(x => x.Valor <= max).ToList();

			Produtos = lista;
		}

		private void Incluir()
		{
			Editando = true;
			ProdutoSelecionado = null;
			Nome = Codigo = Valor = "";
			OnPropertyChanged(nameof(Nome));
			OnPropertyChanged(nameof(Codigo));
			OnPropertyChanged(nameof(Valor));
		}

		private void Editar()
		{
			if (ProdutoSelecionado == null)
			{
				MessageBox.Show("Selecione um produto.");
				return;
			}

			Editando = true;

			Nome = ProdutoSelecionado.Nome;
			Codigo = ProdutoSelecionado.Codigo;
			Valor = ProdutoSelecionado.Valor.ToString();

			OnPropertyChanged(nameof(Nome));
			OnPropertyChanged(nameof(Codigo));
			OnPropertyChanged(nameof(Valor));
		}

		private async Task Excluir()
		{
			try
			{
				if (ProdutoSelecionado == null)
				{
					MessageBox.Show("Selecione um produto.");
					return;
				}

				var confirm = MessageBox.Show("Deseja excluir?", "", MessageBoxButton.YesNo);

				if (confirm != MessageBoxResult.Yes)
					return;

				var ok = await _api.DeleteAsync($"api/Produtos/{ProdutoSelecionado.Id}");

				if (!ok)
				{
					MessageBox.Show("Erro ao excluir.");
					return;
				}

				await CarregarProdutos();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}

		private async Task Salvar()
		{
			try
			{
				if (string.IsNullOrWhiteSpace(Nome) ||
					string.IsNullOrWhiteSpace(Codigo) ||
					!decimal.TryParse(Valor, out var valorDecimal))
				{
					MessageBox.Show("Preencha os dados corretamente.");
					return;
				}

				var produto = new Produto
				{
					Nome = Nome.Trim(),
					Codigo = Codigo.Trim(),
					Valor = valorDecimal
				};

				if (ProdutoSelecionado != null)
				{
					// editar
					produto.Id = ProdutoSelecionado.Id;
					await _api.PutAsync($"api/Produtos/{produto.Id}", produto);
				}
				else
				{
					// inserir
					await _api.PostAsync<Produto>("api/Produtos", produto);
				}

				Editando = false;

				await CarregarProdutos();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}

		private void Cancelar()
		{
			Editando = false;
		}
	}
}