using ProductCatalog.DTOs;
using ProductCatalog.Entities;
using ProductCatalog.Repositories;

namespace ProductCatalog.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public List<CategoriaDTO> GetAll()
        {
            return _repository.GetAll()
                .Select(c => new CategoriaDTO
                {
                    CategoriaID = c.CategoriaID,
                    Nome = c.Nome
                }).ToList();
        }

        public CategoriaDTO GetById(int id)
        {
            var c = _repository.GetById(id);
            if (c == null) return null;

            return new CategoriaDTO
            {
                CategoriaID = c.CategoriaID,
                Nome = c.Nome
            };
        }

        public CategoriaDTO Criar(CategoriaPostDTO dto)
        {
            if (_repository.ExistsByName(dto.Nome))
                throw new Exception("Já existe uma categoria com esse nome");

            var categoria = new Categoria
            {
                Nome = dto.Nome
            };

            _repository.Add(categoria);

            return new CategoriaDTO
            {
                CategoriaID = categoria.CategoriaID,
                Nome = categoria.Nome
            };
        }

        public List<Produto> GetProdutosDaCategoria(int id)
        {
            var produtos = _repository.GetProdutosDaCategoria(id);

            if (produtos == null)
                throw new Exception("Categoria não encontrada");

            return produtos;
        }
    }
}