using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    [TestFixture]
    public class OrderGrayBoxTests
    {
        [Test]
        public void CreateOrder_ShouldCreateOrder_WhenCartHasItems()
        {
            var cart = new Cart();
            var product = new Product(1, "Monitor", 1500, 3);
            cart.AddProduct(product, 1);

            var orderService = new OrderService(new PaymentService());

            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Not.Null);
            Assert.That(order.TotalAmount, Is.EqualTo(1500));
        }

        [Test]
        public void CreateOrder_ShouldNotCreateOrder_WhenCartIsEmpty()
        {
            var cart = new Cart();
            var orderService = new OrderService(new PaymentService());

            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Null);
        }

        [Test]
        public void CreateOrder_ShouldNotCreateOrder_WhenTotalIsBelowMinimum()
        {
            var cart = new Cart();
            var product = new Product(1, "Cable", 50, 5);
            cart.AddProduct(product, 1);

            var orderService = new OrderService(new PaymentService(), 100);

            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Null);
        }

        [Test]
        public void CreateOrder_ShouldCreateOrder_WhenTotalEqualsMinimum()
        {
            var cart = new Cart();
            var product = new Product(1, "Charger", 100, 5);
            cart.AddProduct(product, 1);

            var orderService = new OrderService(new PaymentService(), 100);

            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Not.Null);
        }

        [Test]
        public void CreateOrder_ShouldNotCreateOrder_WhenProductStockIsZero()
        {
            var cart = new Cart();
            var product = new Product(1, "Out-of-Stock Item", 200, 0);
            cart.AddProduct(product, 1);

            var orderService = new OrderService(new PaymentService(), 100);

            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Null);
        }
    }
}
