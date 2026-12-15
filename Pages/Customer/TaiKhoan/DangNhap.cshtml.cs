using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FreshGo.Pages.Customer.TaiKhoan
{
    public class DangNhapModel : PageModel
    {
        [BindProperty] public string TaiKhoan { get; set; } = string.Empty;
        [BindProperty] public string MatKhau { get; set; } = string.Empty;
        [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
        public string? LoiDangNhap { get; set; }

        public IActionResult OnGet(string? handler)
        {
            if (handler == "Logout")
            {
                Response.Cookies.Delete("FreshGo_CustomerLoggedIn");
                Response.Cookies.Delete("FreshGo_CustomerName");
                TempData["ThongBao"] = "Bạn đã đăng xuất khỏi tài khoản khách hàng!";
                return RedirectToPage("/Customer/TrangChu/Index");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if ((TaiKhoan?.Trim().Equals("khach1", StringComparison.OrdinalIgnoreCase) == true || TaiKhoan?.Trim() == "0909888777") && MatKhau == "123456")
            {
                var opts = new CookieOptions { Expires = DateTimeOffset.Now.AddDays(1), HttpOnly = false };
                Response.Cookies.Append("FreshGo_CustomerLoggedIn", "true", opts);
                Response.Cookies.Append("FreshGo_CustomerName", "Khách Trần B", opts);
                TempData["ThongBao"] = "Đăng nhập thành công! Chào mừng Khách Trần B.";
                if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl)) return Redirect(ReturnUrl);
                return RedirectToPage("/Customer/TrangChu/Index");
            }
            LoiDangNhap = "Sai tài khoản hoặc mật khẩu (Dùng: khach1 / 123456).";
            return Page();
        }
    }
}