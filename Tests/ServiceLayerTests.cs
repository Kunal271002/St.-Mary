using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Moq;
using StMary.Data;
using StMary.Models;
using StMary.Services;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

public class ServiceLayerTests
{
    private readonly ServiceLayer _serviceLayer;
    private readonly Mock<ApplicationDbContext> _mockDbContext;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public ServiceLayerTests()
    {
        _mockDbContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());
        _mockConfiguration = new Mock<IConfiguration>();
        _serviceLayer = new ServiceLayer(_mockDbContext.Object, _mockConfiguration.Object);
    }

    [Fact]
    public async Task GetArticles_ReturnsListOfArticles()
    {
        // Arrange
        var contents = new List<Content>
        {
            new Content { Type = (int)ContentType.Article, Post = JsonConvert.SerializeObject(new Article { Id = 1, Title = "Test Article 1" }) },
            new Content { Type = (int)ContentType.Article, Post = JsonConvert.SerializeObject(new Article { Id = 2, Title = "Test Article 2" }) }
        }.AsQueryable();

        var mockSet = new Mock<DbSet<Content>>();
        mockSet.As<IQueryable<Content>>().Setup(m => m.Provider).Returns(contents.Provider);
        mockSet.As<IQueryable<Content>>().Setup(m => m.Expression).Returns(contents.Expression);
        mockSet.As<IQueryable<Content>>().Setup(m => m.ElementType).Returns(contents.ElementType);
        mockSet.As<IQueryable<Content>>().Setup(m => m.GetEnumerator()).Returns(contents.GetEnumerator());

        _mockDbContext.Setup(db => db.Contents).Returns(mockSet.Object);

        // Act
        var result = await _serviceLayer.GetArticles();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Test Article 1", result[0].Title);
        Assert.Equal("Test Article 2", result[1].Title);
    }
}
