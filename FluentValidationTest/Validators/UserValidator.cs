using FluentValidation;
using ValidationTest.Models;

public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        RuleFor(user => user.Name)
            .NotEmpty().WithMessage("Имя не должно быть пустым")
            .MinimumLength(2).WithMessage("Имя должно содержать минимум 2 символа");

        RuleFor(user => user.Age)
            .GreaterThan(0).WithMessage("Возраст должен быть больше нуля")
            .LessThan(150).WithMessage("Возраст должен быть меньше 150");

        RuleFor(user => user.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Email должен быть действительным");
    }
}
