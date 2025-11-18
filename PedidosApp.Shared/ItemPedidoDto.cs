namespace PedidosApp.Shared
{
	public class ItemPedidoDto
	{
		public int ProdutoId { get; set; }
		public int Quantidade { get; set; }
		public string NomeProduto { get; set; } = string.Empty;
		public decimal ValorUnitario { get; set; }
		public decimal TotalItem { get; set; }
	}
}
