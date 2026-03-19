using ProductCatalog.Entities;
using ProductCatalog.DTOs;

namespace ProductCatalog.Repositories
{
    public interface IProdutoRepository
    {
        List<Produto> GetAll();
        Produto GetById(int id);
        void Add(Produto produto);
        void Update(Produto produto);
        void Delete(Produto produto);
        bool ExistsByName(string nome, int? excludeId = null);
        bool ExistsCategoria(int categoriaId);
    }
}