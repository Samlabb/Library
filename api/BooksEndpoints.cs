using System;
using System.Linq;
using Library.Dto.request;
using Library.Repositories;
using Library.Services;

namespace Library.Api;

public static class BooksEndpoints
{
    public static RouteGroupBuilder MapBooksEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/books").WithTags("Books");

        group.MapGet("/", (ICatalogService catalog, Library.Dto.IMapper mapper) =>
            Results.Ok(catalog.GetAllBooks().Select(mapper.Map)));

        group.MapGet("/{id:int}", (int id, ICatalogService catalog, Library.Dto.IMapper mapper) =>
        {
            var book = catalog.GetAllBooks().FirstOrDefault(b => b.Id == id);
            return book is null ? Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "Книга не найдена" }) : Results.Ok(mapper.Map(book));
        });

        group.MapPost("/", (CreateBookRequest req, ICatalogService catalog, Library.Dto.IMapper mapper) =>
        {
            try
            {
                var book = catalog.AddBook(req.Title, req.Author, req.GenreId, req.Price, req.TotalCopies);
                return Results.Created($"/api/books/{book.Id}", mapper.Map(book));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new Library.Dto.response.ErrorResponse { Message = ex.Message });
            }
        });

        group.MapDelete("/{id:int}", (int id, IBookRepository books) =>
        {
            var book = books.GetById(id);
            if (book is null)
            {
                return Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "книга не найдена" });
            }

            books.Delete(id);
            return Results.Ok();
        });

        return api;
    }
}