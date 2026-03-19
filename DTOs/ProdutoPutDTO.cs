namespace ProductCatalog.DTOs
{
    public class ProdutoPutDTO
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public int CategoriaID { get; set; }
    }
}
