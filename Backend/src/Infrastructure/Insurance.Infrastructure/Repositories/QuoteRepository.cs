using Insurance.Application.Interfaces;
using Insurance.Application.Models;
using Insurance.Infrastructure.Persistence.Mongo;
using Insurance.Infrastructure.Persistence.Mongo.Documents;

namespace Insurance.Infrastructure.Repositories;

// Implementación de IQuoteRepository: inserta historial de cotizaciones en la colección MongoDB quotes.
public sealed class QuoteRepository(MongoContext mongoContext) : IQuoteRepository
{
    public Task InsertAsync(SavedQuote quote, CancellationToken cancellationToken)
    {
        var quoteDocument = new QuoteDocument
        {
            Id = quote.Id.ToString(),
            RulesVersion = quote.RulesVersion,
            Premium = quote.Premium,
            InsuredValue = quote.InsuredValue,
            Province = quote.Province,
            PropertyType = quote.PropertyType,
            CoverageLevel = quote.CoverageLevel,
            CreatedAt = quote.CreatedAt
        };
        return mongoContext.Quotes.InsertOneAsync(quoteDocument, cancellationToken: cancellationToken);
    }
}
