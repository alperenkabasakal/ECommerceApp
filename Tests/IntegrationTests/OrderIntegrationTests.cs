using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.IntegrationTests
{
    [TestFixture]
    public class OrderIntegrationTests
    {
        [Test]
        public void FullShoppingProcess_ShouldComplete_WhenPaymentIsSuccessful()
        {
            var product = new Product(1, "Gaming Mouse", 500, 10);
            var cart = new Cart();
            var paymentService = new PaymentService();
            var orderService = new OrderService(paymentService);

            cart.AddProduct(product, 1);
            var order = orderService.CreateOrder(cart);
            var result = orderService.CompleteOrder(order, true);

            Assert.That(result, Is.True);
            Assert.That(order.IsCompleted, Is.True);
        }

        [Test]
        public void FullShoppingProcess_ShouldNotComplete_WhenPaymentFails()
        {
            var product = new Product(1, "Gaming Keyboard", 800, 10);
            var cart = new Cart();
            var paymentService = new PaymentService();
            var orderService = new OrderService(paymentService);

            cart.AddProduct(product, 1);
            var order = orderService.CreateOrder(cart);
            var result = orderService.CompleteOrder(order, false);

            Assert.That(result, Is.False);
            Assert.That(order.IsCompleted, Is.False);
        }

        [Test]
        public void FullShoppingProcess_ShouldDecreaseStock_AfterOrder()
        {
            var product = new Product(1, "Speaker", 300, 5);
            var cart = new Cart();
            var orderService = new OrderService(new PaymentService());

            cart.AddProduct(product, 2);
            var order = orderService.CreateOrder(cart);
            orderService.CompleteOrder(order, true);

            Assert.That(product.Stock, Is.EqualTo(3));
        }

        [Test]
        public void FullShoppingProcess_ShouldNotCreateOrder_WhenTotalIsBelowMinimum()
        {
            var product = new Product(1, "Small Cable", 50, 5);
            var cart = new Cart();
            var orderService = new OrderService(new PaymentService(), 100);

            cart.AddProduct(product, 1);
            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Null);
        }

        [Test]
        public void FullShoppingProcess_ShouldCreateOrder_WhenTotalIsAboveMinimum()
        {
            var product = new Product(1, "Webcam", 150, 5);
            var cart = new Cart();
            var orderService = new OrderService(new PaymentService(), 100);

            cart.AddProduct(product, 1);
            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Not.Null);
        }

        [Test]
        public void FullShoppingProcess_ShouldApplyDiscountAndCalculateCorrectTotal()
        {
            var product = new Product(1, "Headphones", 500, 10);
            var cart = new Cart();
            cart.AddProduct(product, 1);
            cart.ApplyDiscount(20);

            var orderService = new OrderService(new PaymentService(), 100);
            var order = orderService.CreateOrder(cart);

            Assert.That(order, Is.Not.Null);
            Assert.That(order.TotalAmount, Is.EqualTo(400));
        }
    }
}
