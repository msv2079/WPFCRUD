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
	public class PedidosListViewModel : BaseViewModel
	{
		private readonly ApiClientService _api;

		public PedidosListViewModel(ApiClientService api)
		{
			_api = api;

			PesquisarCommand = new RelayCommand(async _ => await Pesquisar());
			GerarPDFCommand = new RelayCommand(async _ => await GerarPDF());
			MarcarPagoCommand = new RelayCommand(async id => await AlterarStatus((int)id, "Pago"));
			MarcarEnviadoCommand = new RelayCommand(async id => await AlterarStatus((int)id, "Enviado"));
			MarcarRecebidoCommand = new RelayCommand(async id => await AlterarStatus((int)id, "Recebido"));
			VisualizarItensCommand = new RelayCommand(p => VisualizarItens(p as PedidoDto));

			_ = CarregarFiltros();
			_ = CarregarPedidos();
		}

		public List<Pessoa> Pessoas { get; set; }
		public Pessoa PessoaFiltro { get; set; }

		public List<string> Statuses { get; set; } = new()
		{
			"Todos", "Pago", "Enviado", "Recebido", "Pendente"
		};

		public string StatusFiltro { get; set; } = "Todos";

		public List<PedidoDto> Pedidos { get; set; }
		public PedidoDto PedidoSelecionado { get; set; }

		public ICommand PesquisarCommand { get; }
		public ICommand GerarPDFCommand { get; }
		public ICommand MarcarPagoCommand { get; }
		public ICommand MarcarEnviadoCommand { get; }
		public ICommand MarcarRecebidoCommand { get; }
		public ICommand VisualizarItensCommand { get; }

		private async Task CarregarFiltros()
		{
			var pessoas = await _api.GetAsync<List<Pessoa>>("api/Pessoas");

			Pessoas = new List<Pessoa>
			{
				new Pessoa { Id = 0, Nome = "Todos" }
			};

			Pessoas.AddRange(pessoas);
			PessoaFiltro = Pessoas.First();

			OnPropertyChanged(nameof(Pessoas));
			OnPropertyChanged(nameof(PessoaFiltro));
		}

		private async Task CarregarPedidos()
		{
			try
			{
				var lista = await _api.GetAsync<List<PedidoDto>>("api/Pedidos");

				if (PessoaFiltro?.Nome != "Todos")
					lista = lista.Where(x => x.PessoaId == PessoaFiltro.Id).ToList();

				if (StatusFiltro != "Todos")
					lista = lista.Where(x => x.Status == StatusFiltro).ToList();

				Pedidos = lista;
				OnPropertyChanged(nameof(Pedidos));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}

		private Task Pesquisar() => CarregarPedidos();

		private async Task AlterarStatus(int id, string status)
		{
			try
			{
				var ok = await _api.PutAsync($"api/Pedidos/{id}/status", status);

				if (!ok)
				{
					MessageBox.Show($"Erro ao marcar como {status}.");
					return;
				}

				await CarregarPedidos();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}

		private void VisualizarItens(PedidoDto pedido)
		{
			if (pedido == null)
				return;

			var tela = new PedidoItensWindow(pedido.Itens);
			tela.ShowDialog();
		}

		private async Task GerarPDF()
		{
			if (Pedidos == null || Pedidos.Count == 0)
			{
				MessageBox.Show("Nenhum pedido para gerar PDF.");
				return;
			}

			try
			{
				string path = "relatorio_pedidos.pdf";

				if (System.IO.File.Exists(path))
					System.IO.File.Delete(path);

				var doc = new PdfSharpCore.Pdf.PdfDocument();
				var page = doc.AddPage();
				var gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);
				var font = new PdfSharpCore.Drawing.XFont("Arial", 12);

				int y = 40;

				gfx.DrawString("Relatório de Pedidos",
					new PdfSharpCore.Drawing.XFont("Arial", 16),
					PdfSharpCore.Drawing.XBrushes.Black,
					new PdfSharpCore.Drawing.XPoint(40, y));

				y += 40;

				foreach (var p in Pedidos)
				{
					gfx.DrawString($"Pessoa: {p.NomePessoa}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XPoint(40, y)); y += 20;
					gfx.DrawString($"Data: {p.DataVenda:dd/MM/yyyy}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XPoint(40, y)); y += 20;
					gfx.DrawString($"Pagamento: {p.FormaPagamento}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XPoint(40, y)); y += 20;
					gfx.DrawString($"Status: {p.Status}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XPoint(40, y)); y += 20;
					gfx.DrawString($"Valor Total: {p.ValorTotal:C}", font, PdfSharpCore.Drawing.XBrushes.Black, new PdfSharpCore.Drawing.XPoint(40, y)); y += 30;
				}

				doc.Save(path);
				MessageBox.Show("Relatório gerado: " + path);

				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
				{
					FileName = path,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Parse());
			}
		}
	}
}