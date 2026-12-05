using Domain.Publishers;

namespace Tests.Data.Publishers;

public static class PublishersTestData
{
    public static Publisher FirstTestPublisher() => Publisher.New(PublisherId.New(), "А-БА-БА-ГА-ЛА-МА-ГА", "Україна");
    public static Publisher SecondTestPublisher() => Publisher.New(PublisherId.New(), "Видавництво Старого Лева", "Україна");
    public static Publisher ThirdTestPublisher() => Publisher.New(PublisherId.New(), "Видавництво Ранок", "Польща");
}