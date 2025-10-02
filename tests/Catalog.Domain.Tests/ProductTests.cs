using Catalog.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Catalog.Domain.Tests;

public class ProductTests
{
    [Fact]
    public void AdjustStock_ShouldIncreaseQuantity()
    {
        var product = new Product("Test", "Test", 10m, 5, "Category", "image.png");

        product.AdjustStock(5);

        product.AvailableStock.Should().Be(10);
    }
}
