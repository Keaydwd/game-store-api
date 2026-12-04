using FluentValidation;

namespace Application.Games.Commands;

public class UploadGameImageCommandValidator : AbstractValidator<UploadGameImageCommand>
{
    public UploadGameImageCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileStream).NotNull();
    }
}