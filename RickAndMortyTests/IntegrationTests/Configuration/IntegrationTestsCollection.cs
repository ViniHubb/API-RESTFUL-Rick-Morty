using Xunit;
namespace RickAndMortyTests.IntegrationTests.Configuration
{
    [CollectionDefinition("IntegrationTests")]
    public class IntegrationTestsCollection : ICollectionFixture<CustomWebApplicationFactory> { }
}
