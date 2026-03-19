using ProductCatalog.Entities;

namespace ProductCatalog.Repositories
{
    public interface ICategoriaRepository
    {
        List<Categoria> GetAll();
        Categoria GetById(int id);
        void Add(Categoria categoria);
        List<Produto> GetProdutosDaCategoria(int id);
        bool ExistsByName(string nome);
    }
}