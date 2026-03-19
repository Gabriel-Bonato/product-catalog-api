using ProductCatalog.DTOs;
using ProductCatalog.Entities;

namespace ProductCatalog.Services
{
    public interface ICategoriaService
    {
        List<CategoriaDTO> GetAll();
        CategoriaDTO GetById(int id);
        CategoriaDTO Criar(CategoriaPostDTO dto);
        List<Produto> GetProdutosDaCategoria(int id);
    }
}