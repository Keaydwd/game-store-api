namespace Application.Common.Settings;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    public string RootPath { get; init; } = "uploads";
}