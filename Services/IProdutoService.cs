using ProductCatalog.DTOs;
using ProductCatalog.Entities;

namespace ProductCatalog.Services
{
    public interface IProdutoService
    {
        List<ProdutoDTO> GetAll();
        ProdutoDTO GetById(int id);
        Produto Criar(ProdutoPostDTO dto);
        Produto Atualizar(int id, ProdutoPutDTO dto, bool paramEspecial);
        bool Deletar(int id);
        Categoria GetCategoriaDoProduto(int id);
    }
}