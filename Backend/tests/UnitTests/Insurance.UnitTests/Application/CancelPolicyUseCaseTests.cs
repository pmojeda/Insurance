using FluentAssertions;
using Insurance.Application.Exceptions;
using Insurance.Application.Interfaces;
using Insurance.Application.UseCases.Policies.CancelPolicy;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using Insurance.Domain.ValueObjects;
using Moq;

namespace Insurance.UnitTests.Application;

// Pruebas de ownership en CancelPolicyUseCase: solo el UserId de la póliza puede cancelarla.
public sealed class CancelPolicyUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_throws_when_user_does_not_own_policy()
    {
        var policyRepo = new Mock<IPolicyRepository>();
        policyRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Policy
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Status = PolicyStatus.Active,
                CoverageLevel = CoverageLevel.Basic,
                CreatedAt = DateTimeOffset.UtcNow,
                InsuredProperty = new InsuredProperty
                {
                    Type = PropertyType.House,
                    InsuredValue = 1,
                    Address = new Address("Calle 1", "Ciudad", "Provincia", "1000", "AR")
                }
            });

        var useCase = new CancelPolicyUseCase(policyRepo.Object, new CancelPolicyValidator());

        var act = async () => await useCase.ExecuteAsync(new CancelPolicyInput
        {
            UserId = Guid.NewGuid(),
            PolicyId = Guid.NewGuid()
        }, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAppException>();
    }
}
