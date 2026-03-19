using FluentValidation;
using ProductCatalog.DTOs;

namespace ProductCatalog.Validators
{
    public class CategoriaPostDTOValidator : AbstractValidator<CategoriaPostDTO>
    {
        public CategoriaPostDTOValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome da categoria é obrigatório")
                .MinimumLength(3).WithMessage("Nome da categoria deve ter no mínimo 3 caracteres");
        }
    }
}