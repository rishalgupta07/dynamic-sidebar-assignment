using DynamicSidebar.Application.DTOs;
using FluentValidation;

namespace DynamicSidebar.Application.Validators;

public class CreateMenuDtoValidator : AbstractValidator<CreateMenuDto>
{
    public CreateMenuDtoValidator()
    {
        RuleFor(x => x.Label)
            .NotEmpty().WithMessage("Label is required.")
            .MaximumLength(100).WithMessage("Label must not exceed 100 characters.");

        RuleFor(x => x.Path)
            .MaximumLength(200).WithMessage("Path must not exceed 200 characters.")
            .Must((dto, path) => dto.ParentId == null || !string.IsNullOrWhiteSpace(path))
            .WithMessage("Path is required for child menus.");

        RuleFor(x => x.OrderNo)
            .GreaterThanOrEqualTo(0).WithMessage("Order number must be 0 or greater.");
    }
}

public class UpdateMenuDtoValidator : AbstractValidator<UpdateMenuDto>
{
    public UpdateMenuDtoValidator()
    {
        RuleFor(x => x.Label)
            .NotEmpty().WithMessage("Label is required.")
            .MaximumLength(100).WithMessage("Label must not exceed 100 characters.");

        RuleFor(x => x.Path)
            .MaximumLength(200).WithMessage("Path must not exceed 200 characters.")
            .Must((dto, path) => dto.ParentId == null || !string.IsNullOrWhiteSpace(path))
            .WithMessage("Path is required for child menus.");

        RuleFor(x => x.OrderNo)
            .GreaterThanOrEqualTo(0).WithMessage("Order number must be 0 or greater.");
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
    }
}

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters.");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");
        RuleFor(x => x.RoleId)
            .GreaterThan(0).WithMessage("Role is required.");
    }
}
