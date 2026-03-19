namespace ProductCatalog.DTOs
{
    public class ProdutoDTO
    {
        public int ProdutoID { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        public string CategoriaNome { get; set; }
    }
}