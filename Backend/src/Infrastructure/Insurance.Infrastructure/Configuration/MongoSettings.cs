namespace Insurance.Infrastructure.Configuration;

// Cadena de conexión y nombre de base MongoDB (sección Mongo en appsettings).
public sealed class MongoSettings
{
    public const string SectionName = "Mongo";

    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "insurance";
}
