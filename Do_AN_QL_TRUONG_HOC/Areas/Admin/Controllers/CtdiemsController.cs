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
    public class CtdiemsController : Controller
    {
        private readonly QlUniversityContext _context;

        public CtdiemsController(QlUniversityContext context)
        {
            _context = context;
        }
        // =======================================================
        // CẬP NHẬT HÀM INDEX: THÊM TÍNH NĂNG TÌM KIẾM
        // =======================================================
        public async Task<IActionResult> Index(string searchMaSV)
        {
            // 1. Tạo câu truy vấn cơ bản (chưa chạy xuống DB ngay)
            var query = _context.Ctdiems
                .Include(c => c.MonHoc)
                .Include(c => c.SinhVien)
                .AsQueryable();

            // 2. Nếu người dùng có nhập từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchMaSV))
            {
                // Lọc theo Mã sinh viên (chuyển về chữ thường để tìm kiếm không phân biệt hoa/thường)
                query = query.Where(c => c.SinhVien.MaSv.ToLower().Contains(searchMaSV.ToLower()));

                // Giữ lại từ khóa trên ô tìm kiếm để người dùng biết họ đang tìm gì
                ViewBag.CurrentSearch = searchMaSV;
            }

            // 3. Thực thi truy vấn và trả về View
            var result = await query.ToListAsync();
            return View(result);
        }
        // GET: Admin/Ctdiems/Create
        public IActionResult Create()
        {
            // Tải danh sách sinh viên lên trước
            ViewBag.SinhVienId = _context.Sinhviens.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.MaSv + " - " + s.TenSv
            }).ToList();

            // Môn học ban đầu để trống, đợi AJAX tải về sau khi chọn Sinh viên
            ViewBag.MonHocId = new List<SelectListItem>();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetMonHocsBySinhVien(int sinhVienId)
        {
            // 1. Tìm thông tin lớp học của sinh viên
            var sinhVien = await _context.Sinhviens.FirstOrDefaultAsync(s => s.Id == sinhVienId);
            if (sinhVien == null || sinhVien.LopId == null)
            {
                return Json(new List<object>()); // Trả về mảng rỗng nếu không tìm thấy
            }

            // 2. Dựa vào LopId tra cứu bảng PHANCONG để tìm danh sách Id các môn học lớp này đang học
            var monHocIds = await _context.Phancongs
                .Where(p => p.LopId == sinhVien.LopId)
                .Select(p => p.MonHocId)
                .Distinct() // Tránh trùng lặp môn học
                .ToListAsync();

            // 3. Lấy ra danh sách thông tin môn học chi tiết
            var monHocs = await _context.Monhocs
                .Where(m => monHocIds.Contains(m.Id))
                .Select(m => new {
                    id = m.Id,
                    maMon = m.MaMon,
                    tenMon = m.TenMon
                })
                .ToListAsync();

            return Json(monHocs); // Trả về định dạng dữ liệu JSON cho JavaScript xử lý
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SinhVienId,MonHocId,DiemQuaTrinh,DiemCuoiKy")] Ctdiem ctdiem)
        {
            ModelState.Remove("MonHoc");
            ModelState.Remove("SinhVien");

            if (ModelState.IsValid)
            {
                // Kiểm tra trùng lặp
                var daCoDiem = await _context.Ctdiems.AnyAsync(c => c.SinhVienId == ctdiem.SinhVienId && c.MonHocId == ctdiem.MonHocId);
                if (daCoDiem)
                {
                    ModelState.AddModelError("", "Sinh viên này đã có điểm của môn học lựa chọn!");
                    TảiDanhSáchDropdown(ctdiem);
                    return View(ctdiem);
                }

                // Tính điểm TB tự động
                if (ctdiem.DiemQuaTrinh.HasValue && ctdiem.DiemCuoiKy.HasValue)
                {
                    ctdiem.DiemTb = Math.Round((ctdiem.DiemQuaTrinh.Value * 0.3) + (ctdiem.DiemCuoiKy.Value * 0.7), 2);
                }

                _context.Add(ctdiem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            TảiDanhSáchDropdown(ctdiem);
            return View(ctdiem);
        }
        // GET: Admin/Ctdiems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ctdiem = await _context.Ctdiems
                .Include(c => c.MonHoc)
                .Include(c => c.SinhVien)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ctdiem == null) return NotFound();

            return View(ctdiem);
        }

        private void TảiDanhSáchDropdown(Ctdiem ctdiem)
        {
            ViewBag.SinhVienId = _context.Sinhviens.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.MaSv + " - " + s.TenSv,
                Selected = s.Id == ctdiem.SinhVienId
            }).ToList();

            ViewBag.MonHocId = new SelectList(_context.Monhocs, "Id", "TenMon", ctdiem.MonHocId);
        }
    }
}