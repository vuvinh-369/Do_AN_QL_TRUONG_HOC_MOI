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
    public class HomeController : Controller
    {
        private readonly QlUniversityContext _context;

        public HomeController(QlUniversityContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var username = User.Identity?.Name;
            var account = await _context.Taikhoans
                .Include(t => t.Sinhviens)
                .ThenInclude(s => s.Lop)
                .FirstOrDefaultAsync(t => t.TenDangNhap == username);

            var sinhVien = account?.Sinhviens.FirstOrDefault();

            if (sinhVien == null)
            {
                return Content("Lỗi: Không tìm thấy hồ sơ sinh viên.");
            }

            // --- CẬP NHẬT: Lấy thông báo ---
            var thongBao = await _context.Thongbaos
                .Where(t => t.LoaiTb == "All" ||
                            t.LoaiTb == "SinhVien" ||
                            (t.LoaiTb == "Personal" && t.TaiKhoanId == account.Id))
                .OrderByDescending(t => t.ThoiGianGuiTb)
                .ToListAsync();

            ViewBag.ThongBao = thongBao;
            // -------------------------------

            return View(sinhVien);
        }
    }
}