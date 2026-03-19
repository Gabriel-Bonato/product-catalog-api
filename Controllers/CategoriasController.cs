using Microsoft.AspNetCore.Mvc;
using ProductCatalog.DTOs;
using ProductCatalog.Services;

namespace ProductCatalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var categorias = _service.GetAll();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var categoria = _service.GetById(id);

            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }

        [HttpPost]
        public IActionResult Post(CategoriaPostDTO dto)
        {
            var novaCategoria = _service.Criar(dto);
            return Ok(novaCategoria);
        }

        [HttpGet("{id}/produtos")]
        public IActionResult GetProdutosDaCategoria(int id)
        {
            var produtos = _service.GetProdutosDaCategoria(id);

            if (produtos == null || !produtos.Any())
                return NotFound();

            return Ok(produtos);
        }
    }
}