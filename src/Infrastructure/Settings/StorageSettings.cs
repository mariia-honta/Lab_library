namespace Infrastructure.Settings;

public class StorageSettings
{
    public const string SectionName = "Storage";
    public required string RootPath { get; init; }
}