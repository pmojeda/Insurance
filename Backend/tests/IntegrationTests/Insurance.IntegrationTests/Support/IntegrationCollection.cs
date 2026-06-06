namespace Insurance.IntegrationTests.Support;

// Agrupa tests de integración para compartir una sola instancia de IntegrationTestFixture (ICollectionFixture).
[CollectionDefinition("integration")]
public sealed class IntegrationCollection : ICollectionFixture<IntegrationTestFixture>;
