using Catalog.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Catalog.Infrastructure.Persistence;

public class CatalogDbContext
{
    private readonly IMongoDatabase _database;

    public CatalogDbContext(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CatalogMongo") ?? "mongodb://catalog:catalog@mongo:27017";
        var mongoUrl = new MongoUrl(connectionString);
        var clientSettings = MongoClientSettings.FromUrl(mongoUrl);
        clientSettings.SslSettings = new SslSettings { EnabledSslProtocols = System.Security.Authentication.SslProtocols.None };
        var client = new MongoClient(clientSettings);
        _database = client.GetDatabase(mongoUrl.DatabaseName ?? "catalogdb");
    }

    public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");
}
