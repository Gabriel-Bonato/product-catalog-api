using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;
using ProductCatalog.Entities;

namespace ProductCatalog.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Produto> GetAll()
        {
            return _context.Produtos
                .Include(p => p.Categoria)
                .ToList();
        }

        public Produto GetById(int id)
        {
            return _context.Produtos.Include(p => p.Categoria).FirstOrDefault(p => p.ProdutoID == id);
        }

        public void Add(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }

        public void Update(Produto produto)
        {
            _context.SaveChanges();
        }

        public void Delete(Produto produto)
        {
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
        }

        public bool ExistsByName(string nome, int? excludeId = null)
        {
            return _context.Produtos
                .Any(p => p.Nome == nome && (!excludeId.HasValue || p.ProdutoID != excludeId.Value));
        }

        public bool ExistsCategoria(int categoriaId)
        {
            return _context.Categorias.Any(c => c.CategoriaID == categoriaId);
        }
    }
}