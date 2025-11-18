namespace PedidosApp.Shared
{
	public class Pedido
	{
		public int Id { get; set; }
		public int PessoaId { get; set; }
		public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
		public decimal ValorTotal { get; set; }
		public DateTime DataVenda { get; set; }
		public string FormaPagamento { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
