using CrudAntDesign.Application.DTOs;
using FluentValidation;

namespace CrudAntDesign.Application.Validators;

public class AtualizarProdutoDtoValidator : AbstractValidator<AtualizarProdutoDto>
{
    public AtualizarProdutoDtoValidator()
    {
        RuleFor(p => p.Nome).NotEmpty().MaximumLength(150);
        RuleFor(p => p.Descricao).MaximumLength(1000);
        RuleFor(p => p.Preco).GreaterThan(0);
        RuleFor(p => p.Estoque).GreaterThanOrEqualTo(0);
        RuleFor(p => p.Categoria).NotEmpty().MaximumLength(80);
    }
}
