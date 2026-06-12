using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    [TestFixture]
    public class PaymentServiceTests
    {
        [Test]
        public void Pay_ShouldReturnFalse_WhenAmountIsZero()
        {
            var paymentService = new PaymentService();

            var result = paymentService.Pay(0, true);

            Assert.That(result, Is.False);
        }

        [Test]
        public void Pay_ShouldReturnFalse_WhenAmountIsNegative()
        {
            var paymentService = new PaymentService();

            var result = paymentService.Pay(-100, true);

            Assert.That(result, Is.False);
        }

        [Test]
        public void Pay_ShouldReturnTrue_WhenAmountIsPositiveAndPaymentSucceeds()
        {
            var paymentService = new PaymentService();

            var result = paymentService.Pay(500, true);

            Assert.That(result, Is.True);
        }
    }
}
