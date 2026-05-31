using System;
using System.Linq;
using Library.Dto.request;
using Library.Entities;
using Library.Repositories;
using Library.Services;

namespace Library.Api;

public static class LoansEndpoints
{
    public static RouteGroupBuilder MapLoansEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/loans").WithTags("Loans");

        group.MapGet("/", (ILoanService loans, Library.Dto.IMapper mapper) =>
            Results.Ok(loans.GetAllLoans().Select(mapper.Map)));

        group.MapGet("/status/{status:int}", (int status, ILoanService loans, Library.Dto.IMapper mapper) =>
        {
            var s = (LoanStatus)status;
            return Results.Ok(loans.GetLoansByStatus(s).Select(mapper.Map));
        });

        group.MapPost("/", (CreateLoanRequest req, ILoanService loans, Library.Dto.IMapper mapper) =>
        {
            try
            {
                var loan = loans.CreateLoan(req.ReaderId, req.LibrarianId, req.BookIds.ToList(), req.LoanDays);
                return Results.Created($"/api/loans/{loan.Id}", mapper.Map(loan));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new Library.Dto.response.ErrorResponse { Message = ex.Message });
            }
        });

        group.MapPost("/{loanId:int}/return/{bookId:int}", (int loanId, int bookId, ILoanService loans) =>
        {
            bool ok = loans.ReturnBook(loanId, bookId, DateTime.Today);
            return ok
                ? Results.Ok()
                : Results.BadRequest(new Library.Dto.response.ErrorResponse { Message = "Не удалось оформить возврат" });
        });

        group.MapDelete("/{id:int}", (int id, ILoanRepository repository) =>
        {
            var loan = repository.GetById(id);
            if (loan is null)
            {
                return Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "Такая выдача не найдена" });
            }

            if (loan.Items.Any(item => item.ReturnedAt is null))
            {
                return Results.BadRequest(new Library.Dto.response.ErrorResponse
                {
                    Message = "Нельзя удалить выдачу, пока все книги не возвращены"
                });
            }

            repository.Delete(id);
            return Results.Ok();
        });

        return api;
    }
}