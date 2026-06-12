namespace ECommerceApp.Core
{
    public class Order
    {
        public int Id { get; }
        public decimal TotalAmount { get; }
        public bool IsCompleted { get; set; }

        public Order(int id, decimal totalAmount)
        {
            Id = id;
            TotalAmount = totalAmount;
            IsCompleted = false;
        }
    }
}