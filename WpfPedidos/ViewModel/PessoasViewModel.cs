using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfPedidos.Helpers;
using PedidosApp.Shared;
using WpfPedidos.Services;
using WpfPedidos.Views;

namespace WpfPedidos.ViewModel
{
	public class PessoasViewModel : BaseViewModel
	{
		private readonly ApiClientService _api;

		public PessoasViewModel(ApiClientService api)
		{
			_api = api;

			PesquisarCommand = new RelayCommand(async _ => await Pesquisar());
			IncluirCommand = new RelayCommand(_ => Incluir());
			EditarCommand = new RelayCommand(_ => Editar(), _ => PessoaSelecionada != null);
			ExcluirCommand = new RelayCommand(async _ => await Excluir(), _ => PessoaSelecionada != null);
			SalvarCommand = new RelayCommand(async _ => await Salvar());
			CancelarCommand = new RelayCommand(_ => Cancelar());
			IncluirPedidoCommand = new RelayCommand(_ => IncluirPedido(), _ => PessoaSelecionada != null);

			_ = CarregarPessoas();
		}

		public List<Pessoa> Pessoas { get; set; }
		public Pessoa PessoaSelecionada { get; set; }

		public string FiltroNome { get; set; }
		public string FiltroCpf { get; set; }

		public string Nome { get; set; }
		public string Cpf { get; set; }
		public string Endereco { get; set; }

		private bool _editando;
		public bool Editando
		{
			get => _editando;
			set { _editando = value; OnPropertyChanged(); }
		}

		public ICommand PesquisarCommand { get; }
		public ICommand IncluirCommand { get; }
		public ICommand EditarCommand { get; }
		public ICommand ExcluirCommand { get; }
		public ICommand SalvarCommand { get; }
		public ICommand CancelarCommand { get; }
		public ICommand IncluirPedidoCommand { get; }

		private async Task CarregarPessoas()
		{
			Pessoas = await _api.GetAsync<List<Pessoa>>("api/Pessoas");
			OnPropertyChanged(nameof(Pessoas));
		}

		private async Task Pesquisar()
		{
			var lista = await _api.GetAsync<List<Pessoa>>("api/Pessoas");

			if (!string.IsNullOrWhiteSpace(FiltroNome))
				lista = lista.Where(x => x.Nome.Contains(FiltroNome, StringComparison.OrdinalIgnoreCase)).ToList();

			if (!string.IsNullOrWhiteSpace(FiltroCpf))
				lista = lista.Where(x => x.CPF.Contains(FiltroCpf)).ToList();

			Pessoas = lista;
			OnPropertyChanged(nameof(Pessoas));
		}

		private void Incluir()
		{
			Editando = true;
			PessoaSelecionada = null;

			Nome = Cpf = Endereco = "";
			OnPropertyChanged(nameof(Nome));
			OnPropertyChanged(nameof(Cpf));
			OnPropertyChanged(nameof(Endereco));
		}

		private void Editar()
		{
			if (PessoaSelecionada == null)
				return;

			Editando = true;

			Nome = PessoaSelecionada.Nome;
			Cpf = PessoaSelecionada.CPF;
			Endereco = PessoaSelecionada.Endereco;

			OnPropertyChanged(nameof(Nome));
			OnPropertyChanged(nameof(Cpf));
			OnPropertyChanged(nameof(Endereco));
		}

		private async Task Excluir()
		{
			try
			{
				if (PessoaSelecionada == null)
					return;

				var confirm = MessageBox.Show("Excluir?", "", MessageBoxButton.YesNo);

				if (confirm != MessageBoxResult.Yes)
					return;

				var ok = await _api.DeleteAsync($"api/Pessoas/{PessoaSelecionada.Id}");

				if (!ok)
				{
					MessageBox.Show("Erro ao excluir");
					return;
				}

				await CarregarPessoas();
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
					string.IsNullOrWhiteSpace(Cpf))
				{
					throw new Exception("Preencha corretamente.");
				}

				var pessoa = new Pessoa
				{
					Nome = Nome.Trim(),
					CPF = Cpf.Trim(),
					Endereco = Endereco?.Trim()
				};

				if (PessoaSelecionada != null)
				{
					pessoa.Id = PessoaSelecionada.Id;
					await _api.PutAsync($"api/Pessoas/{pessoa.Id}", pessoa);
				}
				else
				{
					await _api.PostAsync<Pessoa>("api/Pessoas", pessoa);
				}

				Editando = false;

				await CarregarPessoas();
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

		private void IncluirPedido()
		{
			if (PessoaSelecionada == null)
				return;

			var tela = new PedidosWindow(_api, PessoaSelecionada);
			tela.ShowDialog();
		}
	}
}