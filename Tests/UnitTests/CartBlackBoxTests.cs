using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    [TestFixture]
    public class CartBlackBoxTests
    {
        [Test]
        public void GetTotalPrice_ShouldReturnCorrectTotal_ForMultipleQuantity()
        {
            var cart = new Cart();
            var product = new Product(1, "USB Cable", 100, 10);

            cart.AddProduct(product, 3);

            Assert.That(cart.GetTotalPrice(), Is.EqualTo(300));
        }

        [Test]
        public void RemoveProduct_ShouldRemoveProduct_FromCart()
        {
            var cart = new Cart();
            var product = new Product(1, "Headphone", 250, 5);

            cart.AddProduct(product, 1);
            cart.RemoveProduct(1);

            Assert.That(cart.Items.Count, Is.EqualTo(0));
        }

        [Test]
        public void IsEmpty_ShouldReturnTrue_WhenCartHasNoItems()
        {
            var cart = new Cart();

            Assert.That(cart.IsEmpty(), Is.True);
        }

        [Test]
        public void ApplyDiscount_ShouldReducePrice_WhenValidDiscountApplied()
        {
            var cart = new Cart();
            var product = new Product(1, "Laptop", 1000, 5);
            cart.AddProduct(product, 1);

            cart.ApplyDiscount(20);

            Assert.That(cart.GetTotalPrice(), Is.EqualTo(800));
        }

        [Test]
        public void ApplyDiscount_ShouldNotChangePrice_WhenDiscountRateIsZero()
        {
            var cart = new Cart();
            var product = new Product(1, "Laptop", 1000, 5);
            cart.AddProduct(product, 1);

            cart.ApplyDiscount(0);

            Assert.That(cart.GetTotalPrice(), Is.EqualTo(1000));
        }
    }
}
