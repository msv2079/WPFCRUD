namespace PedidosApp.Shared
{
	public class ProdutoDto
	{
		public int Id { get; set; }
		public string Nome { get; set; } = string.Empty;
		public string Codigo { get; set; } = string.Empty;
		public decimal Valor { get; set; }
		public string NomeComValor => $"{Nome} - R$ {Valor:N2}";
	}
}
