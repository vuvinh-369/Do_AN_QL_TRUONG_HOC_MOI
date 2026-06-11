using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThongBaoController : Controller
    {
        private readonly QlUniversityContext _context;
        public ThongBaoController(QlUniversityContext context) => _context = context;

        // 1. Danh sách thông báo
        public async Task<IActionResult> Index() => View(await _context.Thongbaos.OrderByDescending(t => t.ThoiGianGuiTb).ToListAsync());

        // 2. Form gửi thông báo mới
        public IActionResult Create()
        {
            ViewBag.TaiKhoanList = _context.Taikhoans.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.TenDangNhap
            }).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Thongbao model, string targetType, int? taiKhoanId)
        {
            model.ThoiGianGuiTb = DateTime.Now;
            model.LoaiTb = targetType; // 'All', 'SinhVien', 'GiangVien', 'Personal'

            // Nếu là gửi cá nhân thì mới lưu TaiKhoanId
            model.TaiKhoanId = (targetType == "Personal") ? taiKhoanId : null;

            _context.Thongbaos.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}