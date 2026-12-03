using Domain.Genres;

namespace Tests.Data.Genres;

public static class GenresTestData
{
    public static Genre FirstTestGenre() => Genre.New(GenreId.New(), "Фентезі");
    public static Genre SecondTestGenre() => Genre.New(GenreId.New(), "Детектив");
    public static Genre ThirdTestGenre() => Genre.New(GenreId.New(), "Історичний роман");
}