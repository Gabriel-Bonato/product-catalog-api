using ProductCatalog.DTOs;
using ProductCatalog.Entities;
using ProductCatalog.Repositories;

namespace ProductCatalog.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public List<ProdutoDTO> GetAll()
        {
            return _repository.GetAll()
                .Select(p => new ProdutoDTO
                {
                    ProdutoID = p.ProdutoID,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    Estoque = p.Estoque,
                    CategoriaNome = p.Categoria.Nome
                }).ToList();
        }

        public ProdutoDTO GetById(int id)
        {
            var p = _repository.GetById(id);
            if (p == null) return null;

            return new ProdutoDTO
            {
                ProdutoID = p.ProdutoID,
                Nome = p.Nome,
                Preco = p.Preco,
                Estoque = p.Estoque,
                CategoriaNome = p.Categoria.Nome
            };
        }

        public Produto Criar(ProdutoPostDTO dto)
        {
            if (_repository.ExistsByName(dto.Nome))
                throw new Exception("Já existe um produto com esse nome");

            if (!_repository.ExistsCategoria(dto.CategoriaID))
                throw new Exception("Categoria não existe");

            var produto = new Produto
            {
                Nome = dto.Nome,
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                CategoriaID = dto.CategoriaID
            };

            _repository.Add(produto);

            return produto;
        }

        public Produto Atualizar(int id, ProdutoPutDTO dto, bool paramEspecial = false)
        {
            var produtoAtual = _repository.GetById(id);
            if (produtoAtual == null) return null;

            if (dto.Estoque < 5 && !paramEspecial)
                throw new Exception("Estoque não pode ser menor que 5");

            if (_repository.ExistsByName(dto.Nome, id))
                throw new Exception("Já existe um produto com esse nome");

            if (!_repository.ExistsCategoria(dto.CategoriaID))
                throw new Exception("Categoria não existe");

            produtoAtual.Nome = dto.Nome;
            produtoAtual.Preco = dto.Preco;
            produtoAtual.Estoque = dto.Estoque;
            produtoAtual.CategoriaID = dto.CategoriaID;

            _repository.Update(produtoAtual);

            return produtoAtual;
        }

        public bool Deletar(int id)
        {
            var produto = _repository.GetById(id);
            if (produto == null) return false;

            if (produto.Estoque > 0)
                throw new Exception("Produto não pode ser removido com estoque maior que zero");

            _repository.Delete(produto);

            return true;
        }

        public Categoria GetCategoriaDoProduto(int id)
        {
            var produto = _repository.GetById(id);
            return produto?.Categoria;
        }
    }
}