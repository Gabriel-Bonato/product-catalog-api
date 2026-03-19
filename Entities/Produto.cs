namespace ProductCatalog.Entities
{
    public class Produto
    {
        public int ProdutoID { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        public int CategoriaID { get; set; }
        public Categoria? Categoria { get; set; }
    }
}
