using FluentAssertions;
using Insurance.Application.Interfaces;
using Insurance.Application.Models;
using Insurance.Application.UseCases.Quotes.CreateQuote;
using Insurance.Domain.Enums;
using Insurance.Domain.Services;
using Moq;

namespace Insurance.UnitTests.Application;

// Pruebas unitarias de CreateQuoteUseCase con repositorios simulados (Moq), sin Mongo ni PostgreSQL.
public sealed class CreateQuoteUseCaseTests
{
    // Con BaseFactor=0.01 e InsuredValue=50000, la prima debe ser 500 y persistir rulesVersion=7.
    [Fact]
    public async Task ExecuteAsync_persists_quote_with_rules_version()
    {
        var rules = new PricingRules
        {
            Version = 7,
            IsActive = true,
            BaseFactor = 0.01m,
            LocationAdjustments = [],
            PropertyTypeAdjustments = [],
            CoverageLevels = []
        };

        var rulesRepo = new Mock<IPricingRulesRepository>();
        rulesRepo.Setup(x => x.GetActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync(rules);

        SavedQuote? capturedQuote = null;
        var quoteRepo = new Mock<IQuoteRepository>();
        quoteRepo.Setup(x => x.InsertAsync(It.IsAny<SavedQuote>(), It.IsAny<CancellationToken>()))
            .Callback<SavedQuote, CancellationToken>((quote, _) => capturedQuote = quote)
            .Returns(Task.CompletedTask);

        var validator = new CreateQuoteValidator();
        var useCase = new CreateQuoteUseCase(rulesRepo.Object, quoteRepo.Object, new PricingEngine(),
            validator);

        var output = await useCase.ExecuteAsync(new CreateQuoteInput
        {
            InsuredValue = 50_000m,
            Province = "Cordoba",
            PropertyType = PropertyType.House,
            CoverageLevel = CoverageLevel.Basic
        }, CancellationToken.None);

        output.RulesVersion.Should().Be(7);
        output.Premium.Should().Be(500.00m);
        capturedQuote.Should().NotBeNull();
        capturedQuote!.RulesVersion.Should().Be(7);
        quoteRepo.Verify(x => x.InsertAsync(It.IsAny<SavedQuote>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // Sin reglas activas en Mongo (simulado como null), el caso de uso debe fallar antes de cotizar.
    [Fact]
    public async Task ExecuteAsync_throws_when_no_active_rules()
    {
        var rulesRepo = new Mock<IPricingRulesRepository>();
        rulesRepo.Setup(x => x.GetActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync((PricingRules?)null);

        var quoteRepo = new Mock<IQuoteRepository>();
        var validator = new CreateQuoteValidator();
        var useCase = new CreateQuoteUseCase(rulesRepo.Object, quoteRepo.Object, new PricingEngine(),
            validator);

        var act = async () => await useCase.ExecuteAsync(new CreateQuoteInput
        {
            InsuredValue = 1,
            Province = "Cordoba",
            PropertyType = PropertyType.House,
            CoverageLevel = CoverageLevel.Basic
        }, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
