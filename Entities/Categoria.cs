using System.Text.Json.Serialization;

namespace ProductCatalog.Entities
{
    public class Categoria
    {
        public int CategoriaID { get; set; }
        public string Nome { get; set; }

        [JsonIgnore]
        public List<Produto>? Produtos { get; set; }
    }
}
