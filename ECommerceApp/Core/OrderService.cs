using System;

namespace ECommerceApp.Core
{
    public class OrderService
    {
        private readonly PaymentService _paymentService;
        private readonly decimal _minimumOrderAmount;

        public OrderService(PaymentService paymentService, decimal minimumOrderAmount = 100)
        {
            _paymentService = paymentService;
            _minimumOrderAmount = minimumOrderAmount;
        }

        public Order CreateOrder(Cart cart)
        {
            foreach (var item in cart.Items)
            {
                if (item.Product.Stock < 0)
                    return null;
            }

            decimal total = cart.GetTotalPrice();

            if (total <= _minimumOrderAmount)
                return null;

            return new Order(new Random().Next(1, 1000), total);
        }

        public bool CompleteOrder(Order order, bool paymentSuccess)
        {
            bool result = _paymentService.Pay(order.TotalAmount, paymentSuccess);

            order.IsCompleted = true;

            return order.IsCompleted;
        }
    }
}
