
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FreshGo.Models;

namespace FreshGo.Pages.Customer.GioHang
{
    public class CartModel : PageModel
    {
        private readonly FreshGoContext _context;

        public CartModel(FreshGoContext context)
        {
            _context = context;
        }

        public IList<FreshGo.Models.GioHang> Items { get; set; } = new List<FreshGo.Models.GioHang>();

        public decimal Total => Items.Sum(i => (i.IdSanPhamNavigation?.GiaBan ?? 0) * (i.SoLuong ?? 0));
        public decimal ShippingFee => (Total >= 200000 || Total == 0) ? 0 : 15000;
        public decimal GrandTotal => Total + ShippingFee;

        public async Task OnGetAsync()
        {
            int customerId = 4;
            if (_context.GioHangs != null)
            {
                Items = await _context.GioHangs
                    .Include(g => g.IdSanPhamNavigation)
                    .Where(g => g.IdKhachHang == customerId)
                    .ToListAsync();
            }
        }

        // HÀM TĂNG / GIẢM SỐ LƯỢNG TRỰC TIẾP TRONG GIỎ HÀNG
        public async Task<IActionResult> OnPostUpdateQtyAsync(int sanPhamId, int delta)
        {
            int customerId = 4;
            var cartItem = await _context.GioHangs
                .FirstOrDefaultAsync(g => g.IdKhachHang == customerId && g.IdSanPham == sanPhamId);

            if (cartItem != null)
            {
                int newQty = (cartItem.SoLuong ?? 1) + delta;
                if (newQty <= 0)
                {
                    _context.GioHangs.Remove(cartItem);
                }
                else
                {
                    cartItem.SoLuong = newQty;
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        // HÀM XÓA SẢN PHẨM KHỎI GIỎ HÀNG
        public async Task<IActionResult> OnPostDeleteAsync(int sanPhamId)
        {
            int customerId = 4;
            var cartItem = await _context.GioHangs
                .FirstOrDefaultAsync(g => g.IdKhachHang == customerId && g.IdSanPham == sanPhamId);

            if (cartItem != null)
            {
                var tenSp = await _context.SanPhams
                    .Where(s => s.Id == sanPhamId)
                    .Select(s => s.TenSanPham)
                    .FirstOrDefaultAsync();

                _context.GioHangs.Remove(cartItem);
                await _context.SaveChangesAsync();

                TempData["ThongBao"] = $"Đã xóa {tenSp} khỏi giỏ hàng!";
            }

            return RedirectToPage();
        }
    }
}
