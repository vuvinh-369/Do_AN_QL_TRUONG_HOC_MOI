using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TaikhoansController : Controller
    {
        private readonly QlUniversityContext _context;

        public TaikhoansController(QlUniversityContext context)
        {
            _context = context;
        }

        // =======================================================
        // CẬP NHẬT HÀM INDEX: THÊM TÍNH NĂNG TÌM KIẾM THEO TÊN ĐĂNG NHẬP
        // =======================================================
        public async Task<IActionResult> Index(string searchTenDangNhap)
        {
            // 1. Tạo query cơ bản
            var query = _context.Taikhoans.AsQueryable();

            // 2. Lọc dữ liệu nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchTenDangNhap))
            {
                query = query.Where(t => t.TenDangNhap.ToLower().Contains(searchTenDangNhap.ToLower()));

                // Giữ lại từ khóa hiển thị trên ô tìm kiếm
                ViewBag.CurrentSearch = searchTenDangNhap;
            }

            // 3. Thực thi truy vấn
            var result = await query.ToListAsync();
            return View(result);
        }

        // GET: Admin/Taikhoans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var taikhoan = await _context.Taikhoans.FindAsync(id);
            if (taikhoan == null) return NotFound();

            return View(taikhoan);
        }

        // POST: Admin/Taikhoans/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenDangNhap,MatKhau,GmailTk,VaiTro,TrangThaiTk")] Taikhoan taikhoan)
        {
            if (id != taikhoan.Id) return NotFound();

            // Loại bỏ kiểm tra ModelState cho các trường không hiển thị trên form
            ModelState.Remove("Giangviens");
            ModelState.Remove("Sinhviens");
            ModelState.Remove("Thongbaos");

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy lại dữ liệu cũ từ DB để đối chiếu
                    var tkCu = await _context.Taikhoans.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
                    if (tkCu != null)
                    {
                        taikhoan.TenDangNhap = tkCu.TenDangNhap; // Giữ nguyên tên đăng nhập
                        taikhoan.MatKhau = tkCu.MatKhau;         // Giữ nguyên mật khẩu

                        // CHỐT AN TOÀN: BẢO VỆ QUYỀN ADMIN VÀ BẢN THÂN
                        // Nếu tài khoản cũ là Admin HOẶC là tài khoản đang đăng nhập
                        if (tkCu.VaiTro == "Admin" || tkCu.VaiTro == "Quản trị viên (Admin)" || tkCu.TenDangNhap == User.Identity?.Name)
                        {
                            taikhoan.VaiTro = tkCu.VaiTro; // Bắt buộc lấy lại quyền cũ, cấm giáng cấp!
                        }
                    }

                    _context.Update(taikhoan);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật thông tin tài khoản thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaikhoanExists(taikhoan.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(taikhoan);
        }

        // GET: Admin/Taikhoans/ResetPassword/5
        public async Task<IActionResult> ResetPassword(int? id)
        {
            if (id == null) return NotFound();
            var taikhoan = await _context.Taikhoans.FindAsync(id);
            if (taikhoan == null) return NotFound();

            return View(taikhoan);
        }

        // POST: Admin/Taikhoans/ResetPassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string MatKhauMoi)
        {
            var taikhoan = await _context.Taikhoans.FindAsync(id);
            if (taikhoan == null) return NotFound();

            if (!string.IsNullOrEmpty(MatKhauMoi))
            {
                taikhoan.MatKhau = MatKhauMoi;
                _context.Update(taikhoan);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thay đổi mật khẩu thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Mật khẩu không được để trống!");
            return View(taikhoan);
        }

        // KHÓA / MỞ KHÓA TÀI KHOẢN (Đã bổ sung bảo mật chốt chặn Admin)
        public async Task<IActionResult> ToggleStatus(int? id)
        {
            if (id == null) return NotFound();

            var taikhoan = await _context.Taikhoans.FindAsync(id);
            if (taikhoan == null) return NotFound();

            // CHỐT BẢO VỆ: KHÔNG THỂ KHÓA ADMIN HOẶC CHÍNH BẢN THÂN
            if (taikhoan.VaiTro == "Admin" || taikhoan.VaiTro == "Quản trị viên (Admin)" || taikhoan.TenDangNhap == User.Identity?.Name)
            {
                TempData["ErrorMessage"] = "Lỗi bảo mật: Bạn không được phép khóa tài khoản Quản trị viên!";
                return RedirectToAction(nameof(Index));
            }

            // Đảo ngược trạng thái: Đang true thành false, đang false thành true
            taikhoan.TrangThaiTk = !taikhoan.TrangThaiTk;

            _context.Update(taikhoan);
            await _context.SaveChangesAsync();

            // Thông báo kết quả cho người dùng
            TempData["SuccessMessage"] = taikhoan.TrangThaiTk == true ? "Đã mở khóa tài khoản thành công!" : "Đã khóa tài khoản thành công!";

            return RedirectToAction(nameof(Index));
        }

        private bool TaikhoanExists(int? id)
        {
            return _context.Taikhoans.Any(e => e.Id == id);
        }
    }
}