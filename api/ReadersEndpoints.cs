using System;
using System.Linq;
using Library.Dto.request;
using Library.Dto.response;
using Library.Repositories;
using Library.Services;

namespace Library.Api;

public static class ReadersEndpoints
{
    public static RouteGroupBuilder MapReadersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/readers").WithTags("Readers");

        group.MapGet("/", (IReaderService readers, ILoanService loans, Library.Dto.IMapper mapper) =>
        {
            var allReaders = readers.GetAll();

            var result = allReaders.Select(reader =>
            {
                var borrowed = loans.GetLoansByReader(reader.Id)
                    .SelectMany(loan => loan.Items
                        .Where(item => !item.ReturnedAt.HasValue)
                        .Select(item => new BorrowedBookResponse(loan.Id, item.BookId, item.DueDate)));

                return mapper.Map(reader) with { BorrowedBooks = borrowed.ToList() };
            });

            return Results.Ok(result);
        });

        group.MapGet("/{id:int}", (int id, IReaderService readers, ILoanService loans, Library.Dto.IMapper mapper) =>
        {
            var reader = readers.GetById(id);
            if (reader is null)
            {
                return Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "Читатель не найден" });
            }
            var borrowed = loans.GetLoansByReader(reader.Id)
                .SelectMany(loan => loan.Items
                    .Where(item => !item.ReturnedAt.HasValue)
                    .Select(item => new BorrowedBookResponse(loan.Id, item.BookId, item.DueDate)));

            var response = mapper.Map(reader) with { BorrowedBooks = borrowed.ToList() };
            return Results.Ok(response);
        });

        group.MapPost("/", (CreateReaderRequest req, IReaderService readers, Library.Dto.IMapper mapper) =>
        {
            try
            {
                var created = readers.Add(req.FullName, req.Email);
                return Results.Created($"/api/readers/{created.Id}", mapper.Map(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new Library.Dto.response.ErrorResponse { Message = ex.Message });
            }
        });

        group.MapDelete("/{id:int}", (int id, IReaderRepository repository) =>
        {
            var existing = repository.GetById(id);
            if (existing is null)
            {
                return Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "Читатель не найден." });
            }

            repository.Delete(id);
            return Results.Ok();
        });

        return api;
    }
}