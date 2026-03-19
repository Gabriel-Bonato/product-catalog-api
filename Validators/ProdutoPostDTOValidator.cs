using FluentValidation;
using ProductCatalog.DTOs;

namespace ProductCatalog.Validators
{
    public class ProdutoPostDTOValidator : AbstractValidator<ProdutoPostDTO>
    {
        public ProdutoPostDTOValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome do produto é obrigatório")
                .MinimumLength(3).WithMessage("Nome do produto deve ter no mínimo 3 caracteres");

            RuleFor(x => x.Preco).GreaterThan(0).WithMessage("Preço deve ser maior que zero");

            RuleFor(x => x.Estoque).GreaterThan(0).WithMessage("Estoque não pode ser menor ou igual a 0");

            RuleFor(x => x.CategoriaID).GreaterThan(0).WithMessage("CategoriaID inválido");
        }
    }
}