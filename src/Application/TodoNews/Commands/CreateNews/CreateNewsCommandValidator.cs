using FluentValidation;

namespace MyProject.Application.TodoNews.Commands.CreateNews;

public class CreateNewsCommandValidator : AbstractValidator<CreateNewsCommand>
{
    public CreateNewsCommandValidator()
    {
        RuleFor(v => v.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(v => v.Content)
            .NotEmpty().WithMessage("Content is required");

        RuleFor(v => v.MenuId)
            .NotEmpty().WithMessage("MenuId is required"); // Guid.Empty check tự động
    }
}
