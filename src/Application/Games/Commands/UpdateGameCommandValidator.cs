using FluentValidation;

namespace Application.Games.Commands;

public class UpdateGameCommandValidator : AbstractValidator<UpdateGameCommand>
{
    public UpdateGameCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(500);
        RuleFor(x => x.GenreIds).NotEmpty();
        RuleForEach(x => x.GenreIds).NotEmpty();
        RuleFor(x => x.Details!.Developer).MaximumLength(255).When(x => x.Details?.Developer is not null);
        RuleFor(x => x.Details!.ReleaseYear).InclusiveBetween(1950, 2100).When(x => x.Details?.ReleaseYear is not null);
        RuleFor(x => x.Details!.Price).GreaterThanOrEqualTo(0m).When(x => x.Details?.Price is not null);
    }
}