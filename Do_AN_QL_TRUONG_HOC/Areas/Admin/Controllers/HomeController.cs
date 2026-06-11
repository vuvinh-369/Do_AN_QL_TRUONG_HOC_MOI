using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Authorize(Roles = "Admin")] // Mở comment nếu bạn có phân quyền
    public class HomeController : Controller
    {
        private readonly QlUniversityContext _context;

        public HomeController(QlUniversityContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Truy vấn đếm số lượng để hiển thị lên Dashboard
            ViewBag.TongSinhVien = await _context.Sinhviens.CountAsync();
            ViewBag.TongGiangVien = await _context.Giangviens.CountAsync();
            ViewBag.TongLopHoc = await _context.Lophocs.CountAsync();

            // Đếm số lượng yêu cầu học vụ đang chờ duyệt (Trạng thái = 0 hoặc NULL)
            ViewBag.YeuCauChoDuyet = await _context.Yecauhocvus.CountAsync(y => y.TrangThai == 0 || y.TrangThai == null);

            return View();
        }
    }
}