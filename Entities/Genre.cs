namespace Library.Entities;

public sealed class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public Genre()
    {
    }

    public Genre(string name)
    {
        Name = name;
    }
}
