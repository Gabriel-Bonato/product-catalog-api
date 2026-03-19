using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;
using ProductCatalog.Entities;

namespace ProductCatalog.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Categoria> GetAll()
        {
            return _context.Categorias.ToList();
        }

        public Categoria GetById(int id)
        {
            return _context.Categorias.Find(id);
        }

        public void Add(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            _context.SaveChanges();
        }

        public List<Produto> GetProdutosDaCategoria(int id)
        {
            var categoria = _context.Categorias.Include(c => c.Produtos).FirstOrDefault(c => c.CategoriaID == id);

            return categoria?.Produtos.ToList();
        }

        public bool ExistsByName(string nome)
        {
            return _context.Categorias.Any(c => c.Nome == nome);
        }
    }
}