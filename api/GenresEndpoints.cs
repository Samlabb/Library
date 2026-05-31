using Library.Dto.request;
using Library.Dto.response;
using Library.Services;

namespace Library.Api;

public static class GenresEndpoints
{
    public static RouteGroupBuilder MapGenresEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/genres")
            .WithTags("Genres")
            .WithOpenApi();

        group.MapGet("/", (ICatalogService catalog, Library.Dto.IMapper mapper) =>
            Results.Ok(catalog.GetGenres().Select(mapper.Map)));

        group.MapGet("/{id:int}", (int id, ICatalogService catalog, Library.Dto.IMapper mapper) =>
        {
            var genre = catalog.GetGenreById(id);
            return genre is null
                ? Results.NotFound(new ErrorResponse { Message = "Такой жанр не найден" })
                : Results.Ok(mapper.Map(genre));
        });

        group.MapPost("/", (CreateGenreRequest req, ICatalogService catalog, Library.Dto.IMapper mapper) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name))
            {
                return Results.BadRequest(new ErrorResponse { Message = "Название жанра не может быть пустым" });
            }

            var created = catalog.AddGenre(req.Name);
            return Results.Created($"/api/genres/{created.Id}", mapper.Map(created));
        });

        group.MapDelete("/{id:int}", (int id, ICatalogService catalog) =>
        {
            var deleted = catalog.DeleteGenre(id);
            return deleted
                ? Results.Ok()
                : Results.NotFound(new ErrorResponse { Message = "Жанр не найден" });
        });

        return api;
    }
}