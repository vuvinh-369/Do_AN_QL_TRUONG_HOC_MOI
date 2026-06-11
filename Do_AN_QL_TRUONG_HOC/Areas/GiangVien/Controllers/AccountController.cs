using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.GiangVien.Controllers
{
    [Area("GiangVien")]
    [Authorize(Roles = "GiangVien")]
    public class AccountController : Controller
    {
        private readonly QlUniversityContext _context;
        public AccountController(QlUniversityContext context) => _context = context;

        // 1. Hiển thị thông tin giảng viên
        public async Task<IActionResult> Profile()
        {
            var username = User.Identity?.Name;
            // Lấy thông tin tài khoản và giảng viên tương ứng
            var account = await _context.Taikhoans
                .Include(t => t.Giangviens)
                .FirstOrDefaultAsync(t => t.TenDangNhap == username);

            var giangVien = account?.Giangviens.FirstOrDefault();
            if (giangVien == null) return Content("Không tìm thấy hồ sơ giảng viên!");

            return View(giangVien);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPass, string newPass, string confirmPass)
        {
            var username = User.Identity?.Name;
            var account = await _context.Taikhoans.FirstOrDefaultAsync(t => t.TenDangNhap == username);

            if (account == null) return NotFound();

            // 1. Kiểm tra mật khẩu cũ (Giả sử bạn đang lưu plain text, nếu có hash thì dùng hàm Verify tại đây)
            if (account.MatKhau != oldPass)
            {
                TempData["Error"] = "Mật khẩu cũ không chính xác!";
                return RedirectToAction("Profile");
            }

            // 2. Kiểm tra mật khẩu mới khớp nhau
            if (newPass != confirmPass)
            {
                TempData["Error"] = "Mật khẩu mới và xác nhận mật khẩu không khớp!";
                return RedirectToAction("Profile");
            }

            // 3. Kiểm tra độ dài mật khẩu (Ví dụ tối thiểu 6 ký tự)
            if (newPass.Length < 6)
            {
                TempData["Error"] = "Mật khẩu phải có ít nhất 6 ký tự!";
                return RedirectToAction("Profile");
            }

            // 4. Lưu mật khẩu mới
            account.MatKhau = newPass;
            _context.Update(account);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }

    }
}