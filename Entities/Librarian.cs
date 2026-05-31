namespace Library.Entities;

public sealed class Librarian
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime EmployedAt { get; set; }

    public Librarian()
    {
    }

    public Librarian(string fullName, string email, DateTime employedAt)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Имя библиотекаря не может быть пустым", nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Электронная почта не может быть пустой", nameof(email));
        }

        FullName = fullName;
        Email = email;
        EmployedAt = employedAt;
    }
}
