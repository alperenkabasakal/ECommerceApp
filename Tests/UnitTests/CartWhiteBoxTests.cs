using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    [TestFixture]
    public class CartWhiteBoxTests
    {
        [Test]
        public void AddProduct_ShouldAddProduct_WhenStockIsEnough()
        {
            var cart = new Cart();
            var product = new Product(1, "Laptop", 1000, 5);

            cart.AddProduct(product, 1);

            Assert.That(cart.Items.Count, Is.EqualTo(1));
        }

        [Test]
        public void AddProduct_ShouldNotAddProduct_WhenStockIsZero()
        {
            var cart = new Cart();
            var product = new Product(1, "Mouse", 100, 0);

            cart.AddProduct(product, 1);

            Assert.That(cart.Items.Count, Is.EqualTo(0));
        }

        [Test]
        public void AddProduct_ShouldIncreaseQuantity_WhenSameProductAddedAgain()
        {
            var cart = new Cart();
            var product = new Product(1, "Keyboard", 200, 10);

            cart.AddProduct(product, 1);
            cart.AddProduct(product, 2);

            Assert.That(cart.Items[0].Quantity, Is.EqualTo(3));
        }

        [Test]
        public void GetTotalPrice_ShouldReturnZero_WhenCartIsEmpty()
        {
            var cart = new Cart();

            Assert.That(cart.GetTotalPrice(), Is.EqualTo(0));
        }

        [Test]
        public void ApplyDiscount_ShouldNotAcceptInvalidRate_WhenRateExceedsHundred()
        {
            var cart = new Cart();
            var product = new Product(1, "Monitor", 500, 3);
            cart.AddProduct(product, 1);

            cart.ApplyDiscount(150);

            Assert.That(cart.GetTotalPrice(), Is.GreaterThanOrEqualTo(0));
        }
    }
}
