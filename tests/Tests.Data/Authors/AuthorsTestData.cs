using Domain.Authors;

namespace Tests.Data.Authors;

public static class AuthorsTestData
{
    public static Author FirstTestAuthor() => Author.New(AuthorId.New(), "Максим Кідрук", "Україна", 1984);
    public static Author SecondTestAuthor() => Author.New(AuthorId.New(), "Ліна Костенко", "Україна", 1930);
    public static Author ThirdTestAuthor() => Author.New(AuthorId.New(), "Джордж Орвелл", "Велика Британія", 1903);
}