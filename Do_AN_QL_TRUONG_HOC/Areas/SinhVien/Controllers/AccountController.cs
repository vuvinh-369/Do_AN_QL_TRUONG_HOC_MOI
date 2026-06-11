using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.SinhVien.Controllers
{
    [Area("SinhVien")]
    [Authorize(Roles = "SinhVien")]
    public class AccountController : Controller
    {
        private readonly QlUniversityContext _context;
        public AccountController(QlUniversityContext context) => _context = context;

        // Hiển thị giao diện thông tin cá nhân
        public async Task<IActionResult> Profile()
        {
            var username = User.Identity?.Name;

            var account = await _context.Taikhoans
                .Include(t => t.Sinhviens)
                .ThenInclude(s => s.Lop) // Kéo theo dữ liệu bảng Lớp học
                .FirstOrDefaultAsync(t => t.TenDangNhap == username);

            var sinhVien = account?.Sinhviens.FirstOrDefault();

            if (sinhVien == null)
            {
                return Content("Không tìm thấy hồ sơ sinh viên!");
            }

            return View(sinhVien);
        }

        // Xử lý đổi mật khẩu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPass, string newPass, string confirmPass)
        {
            var username = User.Identity?.Name;
            var account = await _context.Taikhoans.FirstOrDefaultAsync(t => t.TenDangNhap == username);

            if (account == null) return NotFound();

            // Kiểm tra mật khẩu cũ
            if (account.MatKhau != oldPass)
            {
                TempData["Error"] = "Mật khẩu cũ không chính xác!";
                return RedirectToAction("Profile");
            }

            // Kiểm tra mật khẩu mới khớp nhau
            if (newPass != confirmPass)
            {
                TempData["Error"] = "Mật khẩu mới và xác nhận mật khẩu không khớp!";
                return RedirectToAction("Profile");
            }

            // Kiểm tra độ dài an toàn
            if (newPass.Length < 6)
            {
                TempData["Error"] = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                return RedirectToAction("Profile");
            }

            // Lưu thay đổi
            account.MatKhau = newPass;
            _context.Update(account);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }
    }
}