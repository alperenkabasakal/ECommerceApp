namespace ECommerceApp.Core
{
    public class PaymentService
    {
        public bool Pay(decimal amount, bool simulateSuccess)
        {
            if (amount <= 0)
            {
                return false;
            }

            return simulateSuccess;
        }
    }
}