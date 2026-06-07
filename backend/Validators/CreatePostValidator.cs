using FluentValidation;
using ProLink.Application.DTOs.Feed;

namespace ProLink.Application.Validators;

public class CreatePostValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .When(x => x.Media is null || !x.Media.Any())
            .WithMessage("Post must have content or media.");
        RuleFor(x => x.Content).MaximumLength(10000);
    }
}
