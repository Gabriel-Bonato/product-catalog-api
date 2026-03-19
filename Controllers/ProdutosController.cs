using Microsoft.AspNetCore.Mvc;
using ProductCatalog.DTOs;
using ProductCatalog.Services;

namespace ProductCatalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutosController(IProdutoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var produtos = _service.GetAll();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var produto = _service.GetById(id);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        [HttpPost]
        public IActionResult Post(ProdutoPostDTO dto)
        {
            var produto = _service.Criar(dto);
            return Ok(produto);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, ProdutoPutDTO dto, bool paramEspecial = false)
        {
            var produto = _service.Atualizar(id, dto, paramEspecial);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deletado = _service.Deletar(id);

            if (!deletado)
                return NotFound();

            return NoContent();
        }

        [HttpGet("{id}/categorias")]
        public IActionResult GetCategoriasDoProduto(int id)
        {
            var categoria = _service.GetCategoriaDoProduto(id);

            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }
    }
}