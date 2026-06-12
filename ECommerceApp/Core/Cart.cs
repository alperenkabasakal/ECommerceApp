using System.Collections.Generic;
using System.Linq;

namespace ECommerceApp.Core
{
    public class Cart
    {
        private readonly List<CartItem> _items = new List<CartItem>();
        private decimal _discountRate = 0;

        public IReadOnlyList<CartItem> Items => _items;

        public void AddProduct(Product product, int quantity)
        {
            if (product.Stock >= 0)
            {
                var existingItem = _items.FirstOrDefault(x => x.Product.Id == product.Id);

                if (existingItem != null)
                    existingItem.Quantity += quantity;
                else
                    _items.Add(new CartItem(product, quantity));
            }
        }

        public void RemoveProduct(int productId)
        {
            var item = _items.FirstOrDefault(x => x.Product.Id == productId);
            if (item != null)
                _items.Remove(item);
        }

        public void ApplyDiscount(decimal discountRate)
        {
            _discountRate = discountRate;
        }

        public decimal GetDiscountRate() => _discountRate;

        public decimal GetTotalPrice()
        {
            decimal total = 0;

            foreach (var item in _items)
            {
                total += item.Product.Price;
            }

            if (_discountRate > 0)
                total = total - (total * _discountRate);

            return total;
        }

        public bool IsEmpty() => !_items.Any();

        public void Clear() => _items.Clear();
    }
}
