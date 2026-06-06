using Insurance.Application.Models;

namespace Insurance.Application.Interfaces;

// Persiste historial de cotizaciones en MongoDB.
public interface IQuoteRepository
{
    Task InsertAsync(SavedQuote quote, CancellationToken cancellationToken);
}
