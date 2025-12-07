using Xunit;
using Moq;
using Application.Interfaces;
using Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductInventory.Tests;

public class ProductServiceTests
{
    /// <summary>
    /// Tests that GetAllProductsAsync returns a list of products correctly.
    /// Uses a mocked IProductService to simulate data without hitting the database.
    /// Verifies that the returned list is not null, contains exactly one product,
    /// and that the product has the expected name.
    /// </summary>
    [Fact]
    public async Task GetAllProductsAsync_ReturnsAllProducts()
    {
        var mockService = new Mock<IProductService>();
        mockService.Setup(service => service.GetAllProductsAsync())
            .ReturnsAsync(new List<Product>
            {
                new Product { Id = 2, Name = "Mackbook", Description = "Brand new 2025", Quantity = 13.2 }
            });

        var products = await mockService.Object.GetAllProductsAsync();

        Assert.NotNull(products);
        Assert.Single(products);
        Assert.Contains(products, p => p.Name == "Mackbook");
    }
}

