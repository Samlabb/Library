namespace Library.Entities;

public sealed class Reader
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    public Reader()
    {
    }

    public Reader(string fullName, string email, DateTime registeredAt)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Имя читателя не может быть пустым", nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Электронная почта не может быть пустой", nameof(email));
        }

        FullName = fullName;
        Email = email;
        RegisteredAt = registeredAt;
    }
}
