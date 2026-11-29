namespace Domain.Books;

public record BookCoverId(Guid Value)
{
    public static BookCoverId Empty() => new(Guid.Empty);
    public static BookCoverId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}