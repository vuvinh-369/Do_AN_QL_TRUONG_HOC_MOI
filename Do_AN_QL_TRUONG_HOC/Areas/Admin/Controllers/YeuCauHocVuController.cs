using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Authorize(Roles = "Admin")] // Mở comment dòng này nếu bạn có phân quyền
    public class YeuCauHocVuController : Controller
    {
        private readonly QlUniversityContext _context;

        public YeuCauHocVuController(QlUniversityContext context)
        {
            _context = context;
        }

        // 1. Hiển thị danh sách yêu cầu
        public async Task<IActionResult> Index(string filter = "all")
        {
            var query = _context.Yecauhocvus.Include(y => y.SinhVien).AsQueryable();

            // Lọc theo trạng thái nếu cần
            if (filter == "pending") query = query.Where(y => y.TrangThai == 0 || y.TrangThai == null);
            else if (filter == "processed") query = query.Where(y => y.TrangThai == 1 || y.TrangThai == 2);

            // Sắp xếp: Mới nhất lên đầu
            var danhSachYeuCau = await query.OrderByDescending(y => y.NgayGuiYcHv).ToListAsync();

            ViewBag.CurrentFilter = filter;
            return View(danhSachYeuCau);
        }

        // 2. Xử lý Duyệt / Từ chối
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XuLyYeuCau(int id, string phanHoi, string actionType)
        {
            var yeuCau = await _context.Yecauhocvus.FindAsync(id);
            if (yeuCau == null)
            {
                TempData["Error"] = "Không tìm thấy yêu cầu này!";
                return RedirectToAction("Index");
            }

            // Cập nhật phản hồi
            yeuCau.PhanHoi = phanHoi;

            // Kiểm tra Admin bấm nút nào
            if (actionType == "duyet")
            {
                yeuCau.TrangThai = 1; // 1: Đã duyệt
                TempData["Success"] = "Đã phê duyệt yêu cầu thành công!";
            }
            else if (actionType == "tuchoi")
            {
                yeuCau.TrangThai = 2; // 2: Từ chối
                TempData["Success"] = "Đã từ chối yêu cầu!";
            }

            _context.Update(yeuCau);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}