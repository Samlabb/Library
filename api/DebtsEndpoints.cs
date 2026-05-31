using System;
using System.Linq;
using Library.Repositories;
using Library.Services;

namespace Library.Api;

public static class DebtsEndpoints
{
    public static RouteGroupBuilder MapDebtsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/debts").WithTags("Debts");

        group.MapGet("/", (IDebtService debts, Library.Dto.IMapper mapper) =>
            Results.Ok(debts.GetAll().Select(mapper.Map)));

        group.MapGet("/reader/{readerId:int}", (int readerId, IDebtService debts, Library.Dto.IMapper mapper) =>
            Results.Ok(debts.GetByReader(readerId).Select(mapper.Map)));

        group.MapPost("/{debtId:int}/pay", (int debtId, IDebtService debts) =>
        {
            bool ok = debts.MarkPaid(debtId, DateTime.Now);
            return ok ? Results.Ok() : Results.NotFound(new Library.Dto.response.ErrorResponse
                {
                    Message = "Задолженность не найдена или уже оплачена"
                });
        });

        group.MapDelete("/{id:int}", (int id, IDebtRepository repository) =>
        {
            var debt = repository.GetById(id);
            if (debt is null)
            {
                return Results.NotFound(new Library.Dto.response.ErrorResponse { Message = "Задолженность не найдена" });
            }

            repository.Delete(id);
            return Results.Ok();
        });

        return api;
    }
}