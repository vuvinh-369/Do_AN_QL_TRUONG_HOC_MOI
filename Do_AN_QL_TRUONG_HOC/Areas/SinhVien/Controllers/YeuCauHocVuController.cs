using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Do_AN_QL_TRUONG_HOC.Areas.SinhVien.Controllers
{
    [Area("SinhVien")]
    [Authorize(Roles = "SinhVien")]
    public class YeuCauHocVuController : Controller
    {
        private readonly QlUniversityContext _context;

        public YeuCauHocVuController(QlUniversityContext context) => _context = context;

        // 1. Danh sách yêu cầu của sinh viên
        public async Task<IActionResult> Index()
        {
            var username = User.Identity?.Name;
            var account = await _context.Taikhoans.Include(t => t.Sinhviens).FirstOrDefaultAsync(t => t.TenDangNhap == username);
            var sv = account?.Sinhviens.FirstOrDefault();

            if (sv == null) return Content("Lỗi: Không tìm thấy tài khoản!");

            var listYeuCau = await _context.Yecauhocvus
                .Where(y => y.SinhVienId == sv.Id)
                .OrderByDescending(y => y.NgayGuiYcHv)
                .ToListAsync();

            return View(listYeuCau);
        }

        // 2. Form tạo yêu cầu mới
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Yecauhocvu model) // Phải viết đúng y như file trong Models
        {
            var username = User.Identity?.Name;
            var account = await _context.Taikhoans.Include(t => t.Sinhviens).FirstOrDefaultAsync(t => t.TenDangNhap == username);
            var sv = account?.Sinhviens.FirstOrDefault();

            if (ModelState.IsValid)
            {
                model.SinhVienId = sv.Id;
                model.NgayGuiYcHv = DateTime.Now;
                model.TrangThai = 0; // 0: Chờ duyệt

                _context.Yecauhocvus.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã gửi yêu cầu thành công!";
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}