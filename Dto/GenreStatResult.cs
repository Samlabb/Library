namespace Library.Dto;

public class GenreStatResult
{
    public string GenreName { get; set; } = "";

    public int BookCount { get; set; }

    public int TotalCopies { get; set; }

    public decimal TotalCatalogValue { get; set; }
}
