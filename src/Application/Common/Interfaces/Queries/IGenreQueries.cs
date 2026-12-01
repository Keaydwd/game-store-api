using Domain.Genres;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IGenreQueries
{
    Task<Option<Genre>> GetById(GenreId id, CancellationToken cancellationToken);
}