using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PhancongsController : Controller
    {
        private readonly QlUniversityContext _context;

        public PhancongsController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Phancongs
        public async Task<IActionResult> Index()
        {
            var phancongs = _context.Phancongs
                .Include(p => p.GiangVien)
                .Include(p => p.MonHoc)
                .Include(p => p.Lop)
                .Include(p => p.HocKy)
                .Include(p => p.Phong)
                .Include(p => p.DiemDanh);
            return View(await phancongs.ToListAsync());
        }

        private async Task LoadDropdownData(Phancong? phancong = null)
        {
            ViewBag.GiangVienId = new SelectList(await _context.Giangviens.ToListAsync(), "Id", "TenGv", phancong?.GiangVienId);

            var today = DateOnly.FromDateTime(DateTime.Now);
            ViewBag.HocKyId = new SelectList(await _context.Hockies
                .Where(h => h.NgayKetThuc >= today || (phancong != null && h.Id == phancong.HocKyId)).ToListAsync(), "Id", "TenHk", phancong?.HocKyId);

            ViewBag.PhongId = new SelectList(await _context.Phongs
                .Where(p => p.TrangThai == "Trống" || (phancong != null && p.Id == phancong.PhongId)).ToListAsync(), "Id", "MaPhong", phancong?.PhongId);

            if (phancong != null && phancong.GiangVienId != null)
            {
                var gv = await _context.Giangviens.FindAsync(phancong.GiangVienId);
                if (gv != null)
                {
                    ViewBag.MonHocId = new SelectList(await _context.Monhocs.Where(m => m.KhoaId == gv.KhoaId).ToListAsync(), "Id", "TenMon", phancong.MonHocId);
                    ViewBag.LopId = new SelectList(await _context.Lophocs.Where(l => l.KhoaId == gv.KhoaId).ToListAsync(), "Id", "TenLop", phancong.LopId);
                }
            }
            else
            {
                ViewBag.MonHocId = new SelectList(new List<Monhoc>(), "Id", "TenMon");
                ViewBag.LopId = new SelectList(new List<Lophoc>(), "Id", "TenLop");
            }
        }

        // GET: Admin/Phancongs/Create
        public async Task<IActionResult> Create()
        {
            await LoadDropdownData();
            return View();
        }

        // API AJAX: Lọc môn học và lớp học theo Khoa của Giảng Viên
        [HttpGet]
        public async Task<IActionResult> GetFiltersByGiangVien(int giangVienId)
        {
            var gv = await _context.Giangviens.FirstOrDefaultAsync(g => g.Id == giangVienId);
            if (gv == null || gv.KhoaId == null) return Json(new { monHocs = new List<object>(), lopHocs = new List<object>() });

            var monHocs = await _context.Monhocs.Where(m => m.KhoaId == gv.KhoaId).Select(m => new { id = m.Id, ten = m.MaMon + " - " + m.TenMon }).ToListAsync();
            var lopHocs = await _context.Lophocs.Where(l => l.KhoaId == gv.KhoaId).Select(l => new { id = l.Id, ten = l.TenLop }).ToListAsync();

            return Json(new { monHocs, lopHocs });
        }

  
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var phancong = await _context.Phancongs.Include(p => p.GiangVien).FirstOrDefaultAsync(p => p.Id == id);
            if (phancong == null) return NotFound();

            await LoadDropdownData(phancong);
            return View(phancong);
        }

        // POST: Admin/Phancongs/Edit/5
      

        // GET: Admin/Phancongs/Details/5 (Giữ nguyên)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var phancong = await _context.Phancongs.Include(p => p.GiangVien).Include(p => p.MonHoc).Include(p => p.Lop).Include(p => p.HocKy).Include(p => p.Phong).Include(p => p.DiemDanh).FirstOrDefaultAsync(m => m.Id == id);
            if (phancong == null) return NotFound();
            return View(phancong);
        }

        // GET: Admin/Phancongs/Delete/5 (Giữ nguyên)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var phancong = await _context.Phancongs.Include(p => p.GiangVien).Include(p => p.MonHoc).Include(p => p.Lop).FirstOrDefaultAsync(m => m.Id == id);
            if (phancong == null) return NotFound();
            return View(phancong);
        }

        // POST: Admin/Phancongs/Delete/5 (Giữ nguyên)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var phancong = await _context.Phancongs.FindAsync(id);
            if (phancong != null)
            {
                var dd = await _context.Diemdanhs.FindAsync(phancong.DiemDanhId);
                if (dd != null) _context.Diemdanhs.Remove(dd);
                _context.Phancongs.Remove(phancong);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PhancongExists(int id)
        {
            return _context.Phancongs.Any(e => e.Id == id);
        }
        // Hỗ trợ bóc tách chuỗi "2-6" thành Số Bắt Đầu (2) và Kết Thúc (6)
        private bool TryParseTiet(string tietStr, out int start, out int end)
        {
            start = end = 0;
            if (string.IsNullOrEmpty(tietStr)) return false;
            var parts = tietStr.Split('-');
            if (parts.Length == 0 || !int.TryParse(parts[0], out start)) return false;
            end = parts.Length > 1 && int.TryParse(parts[1], out int parsedEnd) ? parsedEnd : start;
            return true;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NgayThangNam,Thu,Ca,GiangVienId,MonHocId,LopId,HocKyId,PhongId,Tiet")] Phancong phancong)
        {
            // Xóa validate hệ thống vì ta tự custom
            ModelState.ClearValidationState("GiangVien"); ModelState.ClearValidationState("MonHoc");
            ModelState.ClearValidationState("Lop"); ModelState.ClearValidationState("HocKy");
            ModelState.ClearValidationState("Phong"); ModelState.ClearValidationState("DiemDanh");

            phancong.Ca = 0; // Không dùng Ca nữa

            if (ModelState.IsValid)
            {
                bool hasError = false;
                if (!TryParseTiet(phancong.Tiet, out int newStart, out int newEnd))
                {
                    ModelState.AddModelError("Tiet", "Định dạng tiết không hợp lệ (VD: 1-6).");
                    hasError = true;
                }

                // 1. KIỂM TRA TRÙNG LỊCH BẰNG THUẬT TOÁN KHOẢNG TIẾT
                var existingInDay = await _context.Phancongs
                    .Where(p => p.NgayThangNam == phancong.NgayThangNam)
                    .ToListAsync();

                foreach (var ex in existingInDay)
                {
                    if (TryParseTiet(ex.Tiet, out int exStart, out int exEnd))
                    {
                        // Công thức kiểm tra 2 đoạn thẳng có giao nhau không
                        bool isOverlap = (newStart <= exEnd) && (newEnd >= exStart);

                        if (isOverlap)
                        {
                            if (ex.GiangVienId == phancong.GiangVienId) { ModelState.AddModelError("", $"Giảng viên này đã kẹt lịch dạy Tiết {ex.Tiet} ngày hôm nay!"); hasError = true; }
                            if (ex.LopId == phancong.LopId) { ModelState.AddModelError("", $"Lớp học này đã kẹt lịch học Tiết {ex.Tiet} môn khác!"); hasError = true; }
                            if (ex.PhongId == phancong.PhongId) { ModelState.AddModelError("", $"Phòng học này đã có người dùng từ Tiết {ex.Tiet}!"); hasError = true; }
                        }
                    }
                }

                if (hasError)
                {
                    await LoadDropdownData(phancong);
                    return View(phancong);
                }

                // 2. THUẬT TOÁN AUTO-MERGE (GỘP CA)
                // Tìm xem có lịch nào cùng GV, Môn, Lớp, Phòng trong ngày này không
                var mergeCandidate = existingInDay.FirstOrDefault(p =>
                    p.GiangVienId == phancong.GiangVienId &&
                    p.MonHocId == phancong.MonHocId &&
                    p.LopId == phancong.LopId &&
                    p.PhongId == phancong.PhongId &&
                    p.HocKyId == phancong.HocKyId);

                if (mergeCandidate != null && TryParseTiet(mergeCandidate.Tiet, out int exStartMerge, out int exEndMerge))
                {
                    bool merged = false;
                    // Nếu tiết mới tiếp nối ngay SAU tiết cũ (VD: Cũ 1-3, Mới 4-6)
                    if (newStart == exEndMerge + 1)
                    {
                        mergeCandidate.Tiet = $"{exStartMerge}-{newEnd}";
                        merged = true;
                    }
                    // Nếu tiết mới tiếp nối ngay TRƯỚC tiết cũ (VD: Cũ 4-6, Mới 1-3)
                    else if (newEnd == exStartMerge - 1)
                    {
                        mergeCandidate.Tiet = $"{newStart}-{exEndMerge}";
                        merged = true;
                    }

                    if (merged)
                    {
                        _context.Update(mergeCandidate);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index)); // Gộp xong thì quay về trang chủ luôn, không tạo dòng mới
                    }
                }

                // 3. NẾU KHÔNG TRÙNG LÀ KHÔNG GỘP ĐƯỢC -> TẠO MỚI BÌNH THƯỜNG
                Diemdanh ddMoi = new Diemdanh
                {
                    MaDd = "DD_" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    NgayDd = phancong.NgayThangNam,
                    TrangThai = "Chưa điểm danh"
                };
                _context.Diemdanhs.Add(ddMoi);
                await _context.SaveChangesAsync();

                phancong.DiemDanhId = ddMoi.Id;
                _context.Add(phancong);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdownData(phancong);
            return View(phancong);
        }

        // Hàm [HttpPost] Edit làm tương tự như Create nhưng bỏ thuật toán Merge (vì sửa thì lưu đè)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NgayThangNam,Thu,Ca,GiangVienId,MonHocId,LopId,HocKyId,PhongId,DiemDanhId,Tiet")] Phancong phancong)
        {
            if (id != phancong.Id) return NotFound();

            ModelState.ClearValidationState("GiangVien"); ModelState.ClearValidationState("MonHoc");
            ModelState.ClearValidationState("Lop"); ModelState.ClearValidationState("HocKy");
            ModelState.ClearValidationState("Phong"); ModelState.ClearValidationState("DiemDanh");

            phancong.Ca = 0;

            if (ModelState.IsValid)
            {
                bool hasError = false;
                if (!TryParseTiet(phancong.Tiet, out int newStart, out int newEnd))
                {
                    ModelState.AddModelError("Tiet", "Định dạng tiết không hợp lệ (VD: 1-6).");
                    hasError = true;
                }

                var existingInDay = await _context.Phancongs
                    .Where(p => p.NgayThangNam == phancong.NgayThangNam && p.Id != phancong.Id)
                    .ToListAsync();

                foreach (var ex in existingInDay)
                {
                    if (TryParseTiet(ex.Tiet, out int exStart, out int exEnd))
                    {
                        bool isOverlap = (newStart <= exEnd) && (newEnd >= exStart);
                        if (isOverlap)
                        {
                            if (ex.GiangVienId == phancong.GiangVienId) { ModelState.AddModelError("", $"Giảng viên đã kẹt lịch dạy Tiết {ex.Tiet}!"); hasError = true; }
                            if (ex.LopId == phancong.LopId) { ModelState.AddModelError("", $"Lớp học đã kẹt lịch học Tiết {ex.Tiet}!"); hasError = true; }
                            if (ex.PhongId == phancong.PhongId) { ModelState.AddModelError("", $"Phòng học đã có người dùng từ Tiết {ex.Tiet}!"); hasError = true; }
                        }
                    }
                }

                if (hasError)
                {
                    await LoadDropdownData(phancong);
                    return View(phancong);
                }

                _context.Update(phancong);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdownData(phancong);
            return View(phancong);
        }
    }
}