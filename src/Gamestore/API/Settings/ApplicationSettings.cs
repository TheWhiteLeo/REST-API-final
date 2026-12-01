namespace API.Settings;

public sealed class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";

    public string[] AllowedCorsOrigins { get; init; } = ["*"];

    public long MaxImageSizeBytes { get; init; } = 5 * 1024 * 1024;
}
