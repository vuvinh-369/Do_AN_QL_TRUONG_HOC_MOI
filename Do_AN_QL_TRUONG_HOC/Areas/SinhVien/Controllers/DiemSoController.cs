using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.SinhVien.Controllers
{
    [Area("SinhVien")]
    [Authorize(Roles = "SinhVien")] // Chặn truy cập trái phép
    public class DiemSoController : Controller
    {
        private readonly QlUniversityContext _context;

        public DiemSoController(QlUniversityContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var username = User.Identity?.Name;

            // 1. Xác định sinh viên đang đăng nhập một cách bảo mật
            var account = await _context.Taikhoans
                .Include(t => t.Sinhviens)
                .FirstOrDefaultAsync(t => t.TenDangNhap == username);

            var sinhVien = account?.Sinhviens.FirstOrDefault();

            if (sinhVien == null)
            {
                return Content("Lỗi: Không tìm thấy hồ sơ sinh viên hợp lệ!");
            }

            // 2. Lấy Bảng Điểm CHỈ CỦA ĐÚNG SINH VIÊN ĐÓ
            // Dùng d.SinhVienId == sinhVien.Id giúp chặn 100% dữ liệu rác từ người khác
            var bangDiem = await _context.Ctdiems
                .Include(d => d.MonHoc) // Kéo theo Tên Môn Học
                .Where(d => d.SinhVienId == sinhVien.Id)
                .OrderByDescending(d => d.Id) // Môn nào mới nhập điểm thì hiện lên trên
                .ToListAsync();

            // Truyền thông tin sinh viên sang View để hiển thị tiêu đề
            ViewBag.SinhVien = sinhVien;

            return View(bangDiem);
        }
    }
}