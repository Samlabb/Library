using Library.Api;
using Library.Dto;
using Library.Repositories;
using Library.Services;
using Library.database;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Библиотека",
        Description = "книги, читатели, библиотекари, выдачи книг и задолженности."
    });
});

var connectionString = builder.Configuration.GetConnectionString("Postgres");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Не указана строка подключения Postgres в конфигурации.");
}

EnsureDatabaseExists(connectionString);
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IReaderRepository, ReaderRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IExpenseTransactionRepository, ExpenseTransactionRepository>();
builder.Services.AddScoped<ILibrarianRepository, LibrarianRepository>();
builder.Services.AddScoped<IDebtRepository, DebtRepository>();
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddScoped<IReaderService, ReaderService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<ILibrarianService, LibrarianService>();
builder.Services.AddScoped<IDebtService, DebtService>();

builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API v1");
    options.RoutePrefix = "swagger";
});

var api = app.MapGroup("/api");
api.MapBooksEndpoints();
api.MapReadersEndpoints();
api.MapLibrariansEndpoints();
api.MapLoansEndpoints();
api.MapDebtsEndpoints();
api.MapGenresEndpoints();
api.MapExpensesEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "корневой адрес, можно открыть /api/books, /api/readers, /api/librarians, /api/loans, /api/debts."
}));

await app.RunAsync();

static void EnsureDatabaseExists(string connectionString)
{
    try
    {
        using var testConnection = new NpgsqlConnection(connectionString);
        testConnection.Open();
        testConnection.Close();
    }
    catch (PostgresException)
    {
        throw;
    }
    catch (Exception)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        var databaseName = builder.Database;

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("В строке подключения не указано имя базы данных.");
        }

        builder.Database = "postgres";

        using var adminConnection = new NpgsqlConnection(builder.ConnectionString);
        adminConnection.Open();

        using var checkCommand = adminConnection.CreateCommand();
        checkCommand.CommandText = "SELECT 1 FROM pg_database WHERE datname = @db";
        checkCommand.Parameters.AddWithValue("db", databaseName);
        var exists = checkCommand.ExecuteScalar();

        if (exists == null)
        {
            using var createCommand = adminConnection.CreateCommand();
            createCommand.CommandText = $"CREATE DATABASE \"{databaseName}\"";
            createCommand.ExecuteNonQuery();
        }

        using var testConnection = new NpgsqlConnection(connectionString);
        testConnection.Open();
        testConnection.Close();
    }
}