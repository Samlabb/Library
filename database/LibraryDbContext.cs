using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.database;

public sealed class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<Reader> Readers { get; set; } = null!;
    public DbSet<Librarian> Librarians { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;
    public DbSet<LoanItem> LoanItems { get; set; } = null!;
    public DbSet<ExpenseTransaction> ExpenseTransactions { get; set; } = null!;
    public DbSet<Debt> Debts { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).IsRequired();
            entity.HasOne(book => book.Genre)
                .WithMany()
                .HasForeignKey(book => book.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(genre => genre.Id);
            entity.Property(genre => genre.Name).IsRequired();
        });

        modelBuilder.Entity<Reader>(entity =>
        {
            entity.HasKey(reader => reader.Id);
            entity.Property(reader => reader.FullName).IsRequired();
            entity.Property(reader => reader.Email).IsRequired();
        });

        modelBuilder.Entity<Librarian>(entity =>
        {
            entity.HasKey(librarian => librarian.Id);
            entity.Property(librarian => librarian.FullName).IsRequired();
            entity.Property(librarian => librarian.Email).IsRequired();
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(loan => loan.Id);
            entity.HasMany(loan => loan.Items)
                .WithOne(item => item.Loan)
                .HasForeignKey(item => item.LoanId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(loan => loan.Reader)
                .WithMany()
                .HasForeignKey(loan => loan.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(loan => loan.Librarian)
                .WithMany()
                .HasForeignKey(loan => loan.LibrarianId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LoanItem>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.DueDate).IsRequired();
            entity.HasOne(item => item.Loan)
                .WithMany(loan => loan.Items)
                .HasForeignKey(item => item.LoanId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(item => item.Book)
                .WithMany(book => book.LoanItems)
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExpenseTransaction>(entity =>
        {
            entity.HasKey(transaction => transaction.Id);
            entity.Property(transaction => transaction.Description).IsRequired();
            entity.Property(transaction => transaction.Amount).IsRequired();
            entity.Property(transaction => transaction.OccurredOn)
                .IsRequired()
                .HasColumnType("text");
        });

        modelBuilder.Entity<Debt>(entity =>
        {
            entity.HasKey(debt => debt.Id);
            entity.HasOne<Reader>()
                .WithMany()
                .HasForeignKey(debt => debt.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}