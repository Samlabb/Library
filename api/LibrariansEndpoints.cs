using System;
using System.Linq;
using Library.Dto.request;
using Library.Repositories;
using Library.Services;

namespace Library.Api;

public static class LibrariansEndpoints
{
    public static RouteGroupBuilder MapLibrariansEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/librarians").WithTags("Librarians");

        group.MapGet("/", (ILibrarianService svc, Library.Dto.IMapper mapper) =>
            Results.Ok(svc.GetAll().Select(mapper.Map)));

        group.MapPost("/", (CreateLibrarianRequest req, ILibrarianService svc, Library.Dto.IMapper mapper) =>
        {
            try
            {
                var created = svc.Add(req.FullName, req.Email);
                return Results.Created($"/api/librarians/{created.Id}", mapper.Map(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new Library.Dto.response.ErrorResponse { Message = ex.Message });
            }
        });

        group.MapDelete("/{id:int}", (int id, ILibrarianRepository repository) =>
        {
            var existing = repository.GetById(id);
            if (existing is null)
            {
                return Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "Библиотекарь не найден" });
            }

            repository.Delete(id);
            return Results.Ok();
        });

        return api;
    }
}