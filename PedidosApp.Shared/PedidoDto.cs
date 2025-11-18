namespace PedidosApp.Shared
{
	public class PedidoDto
	{
		public int Id { get; set; }
		public int PessoaId { get; set; }
		public string NomePessoa { get; set; } = string.Empty;
		public List<ItemPedidoDto> Itens { get; set; } = new List<ItemPedidoDto>();
		public decimal ValorTotal { get; set; }
		public DateTime DataVenda { get; set; }
		public string FormaPagamento { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
