using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    [TestFixture]
    public class ProductBlackBoxTests
    {
        [Test]
        public void Product_ShouldBeCreated_WithValidValues()
        {
            var product = new Product(1, "Phone", 500, 10);

            Assert.That(product.Name, Is.EqualTo("Phone"));
            Assert.That(product.Price, Is.EqualTo(500));
            Assert.That(product.Stock, Is.EqualTo(10));
        }

        [Test]
        public void Product_ShouldNotAllow_NegativePrice()
        {
            var product = new Product(1, "Broken Product", -50, 5);

            Assert.That(product.Price, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void Product_ShouldNotAllow_NegativeStock()
        {
            var product = new Product(1, "Ghost Product", 100, -5);

            Assert.That(product.Stock, Is.GreaterThanOrEqualTo(0));
        }
    }
}
