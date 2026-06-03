using FluentValidation;
using PetConexaoAPI.Models;
using PetConexaoAPI.DTOs;

namespace PetConexaoAPI.Validators
{
    public class UsuarioValidator : AbstractValidator<Usuario>
    {
        public UsuarioValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .Length(3, 100).WithMessage("Nome deve ter entre 3 e 100 caracteres");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email é obrigatório")
                .EmailAddress().WithMessage("Email inválido")
                .Length(5, 100).WithMessage("Email deve ter entre 5 e 100 caracteres");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("Senha é obrigatória")
                .MinimumLength(8).WithMessage("Senha deve ter no mínimo 8 caracteres")
                .Matches(@"[A-Z]").WithMessage("Senha deve conter pelo menos uma letra maiúscula")
                .Matches(@"[a-z]").WithMessage("Senha deve conter pelo menos uma letra minúscula")
                .Matches(@"[0-9]").WithMessage("Senha deve conter pelo menos um número");

            RuleFor(x => x.Telefone)
                .Matches(@"^[0-9\-\+\(\)\s]*$").WithMessage("Telefone inválido")
                .When(x => !string.IsNullOrEmpty(x.Telefone));
        }
    }

    public class CuidadorValidator : AbstractValidator<Cuidador>
    {
        public CuidadorValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .Length(3, 100).WithMessage("Nome deve ter entre 3 e 100 caracteres");

            RuleFor(x => x.Cidade)
                .NotEmpty().WithMessage("Cidade é obrigatória")
                .Length(3, 100).WithMessage("Cidade deve ter entre 3 e 100 caracteres");

            RuleFor(x => x.Preco)
                .GreaterThan(0).WithMessage("Preço deve ser maior que 0")
                .LessThanOrEqualTo(10000).WithMessage("Preço não pode exceder 10000");

            RuleFor(x => x.Descricao)
                .MaximumLength(1000).WithMessage("Descrição não pode ter mais de 1000 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Descricao));

            RuleFor(x => x.Avaliacao)
                .GreaterThanOrEqualTo(0).WithMessage("Avaliação não pode ser negativa")
                .LessThanOrEqualTo(5).WithMessage("Avaliação não pode ser maior que 5");
        }
    }

    public class AgendamentoValidator : AbstractValidator<Agendamento>
    {
        public AgendamentoValidator()
        {
            RuleFor(x => x.UsuarioId)
                .GreaterThan(0).WithMessage("UsuarioId é obrigatório");

            RuleFor(x => x.CuidadorId)
                .GreaterThan(0).WithMessage("CuidadorId é obrigatório");

            RuleFor(x => x.Data)
<<<<<<< HEAD
                .NotEmpty().WithMessage("Data é obrigatória");
=======
                .NotEmpty().WithMessage("Data é obrigatória")
                .GreaterThan(DateTime.UtcNow).WithMessage("Data não pode ser no passado");
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

            RuleFor(x => x.Status)
                .Must(s => s == null || new[] { "pendente", "confirmado", "cancelado", "concluído" }.Contains(s))
                .WithMessage("Status inválido");
<<<<<<< HEAD

            RuleFor(x => x.PetNome)
                .NotEmpty().WithMessage("Nome do pet é obrigatório")
                .MaximumLength(100).WithMessage("Nome do pet não pode ter mais de 100 caracteres");

            RuleFor(x => x.PetTipo)
                .NotEmpty().WithMessage("Tipo do pet é obrigatório")
                .MaximumLength(50).WithMessage("Tipo do pet não pode ter mais de 50 caracteres");

            RuleFor(x => x.PetPorte)
                .NotEmpty().WithMessage("Porte do pet é obrigatório")
                .MaximumLength(50).WithMessage("Porte do pet não pode ter mais de 50 caracteres");

            RuleFor(x => x.Servico)
                .NotEmpty().WithMessage("Serviço é obrigatório")
                .MaximumLength(200).WithMessage("Serviço não pode ter mais de 200 caracteres");

            RuleFor(x => x.CheckIn)
                .NotEmpty().WithMessage("Check-in é obrigatório");

            RuleFor(x => x.Total)
                .GreaterThanOrEqualTo(0).WithMessage("Valor total não pode ser negativo");
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        }
    }

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email é obrigatório")
                .EmailAddress().WithMessage("Email inválido");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("Senha é obrigatória");
        }
    }
}
