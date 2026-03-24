using System.Collections.Generic;
using System.Linq;

namespace WebBanHang_2380615001.Models
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        // Phương thức thêm sản phẩm vào giỏ hàng
        public void AddItem(CartItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existingItem != null)
            {
                // Nếu sản phẩm đã có, chỉ tăng số lượng
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                // Nếu chưa có, thêm mới vào danh sách
                Items.Add(item);
            }
        }

        // Phương thức xóa sản phẩm khỏi giỏ hàng
        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i => i.ProductId == productId);
        }

        // Bạn có thể thêm các phương thức khác như Clear(), GetTotal()...
    }
}
