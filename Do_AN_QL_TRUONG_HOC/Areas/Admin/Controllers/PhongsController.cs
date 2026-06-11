using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PhongsController : Controller
    {
        private readonly QlUniversityContext _context;

        public PhongsController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Phongs
        public async Task<IActionResult> Index()
        {
            var phongs = await _context.Phongs.ToListAsync();

            // =====================================================================
            // THUẬT TOÁN ĐỒNG BỘ TRẠNG THÁI PHÒNG THEO GIỜ THỰC TẾ (ĐỘ CHÍNH XÁC CAO)
            // =====================================================================
            var today = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = DateTime.Now.TimeOfDay; // Lấy cả giờ và phút hiện tại

            // 1. Xác định Ca học hiện tại dựa trên khung giờ quy định chuẩn
            int caHienTai = 0;
            if (currentTime >= new TimeSpan(6, 45, 0) && currentTime <= new TimeSpan(9, 0, 0)) caHienTai = 1;       // Ca 1: 06h45 - 09h00
            else if (currentTime >= new TimeSpan(9, 20, 0) && currentTime <= new TimeSpan(11, 35, 0)) caHienTai = 2;  // Ca 2: 09h20 - 11h35
            else if (currentTime >= new TimeSpan(12, 30, 0) && currentTime <= new TimeSpan(14, 45, 0)) caHienTai = 3; // Ca 3: 12h30 - 14h45
            else if (currentTime >= new TimeSpan(15, 5, 0) && currentTime <= new TimeSpan(17, 20, 0)) caHienTai = 4;  // Ca 4: 15h05 - 17h20
            else if (currentTime >= new TimeSpan(18, 0, 0) && currentTime <= new TimeSpan(20, 15, 0)) caHienTai = 5;  // Ca 5: 18h00 - 20h15

            // Nếu đang trong thời gian nghỉ giải lao giữa các ca (VD: 09h00 đến 09h20), caHienTai sẽ bằng 0 (hệ thống tự báo Trống)

            // 2. Tìm các phòng CÓ LỊCH DẠY khớp với Ngày hôm nay VÀ Ca hiện tại
            var phongDangHoc = await _context.Phancongs
                .Where(p => p.NgayThangNam.HasValue && p.NgayThangNam.Value == today && p.Ca == caHienTai)
                .Select(p => p.PhongId)
                .ToListAsync();

            // 3. Ghi đè trạng thái hiển thị trên giao diện
            foreach (var p in phongs)
            {
                if (p.TrangThai == "Đang sửa chữa") continue;

                if (phongDangHoc.Contains(p.Id))
                {
                    p.TrangThai = "Đang học";
                }
                else
                {
                    p.TrangThai = "Trống";
                }
            }

            return View(phongs);
        }

        // GET: Admin/Phongs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var phong = await _context.Phongs.FirstOrDefaultAsync(m => m.Id == id);
            if (phong == null) return NotFound();

            // Đồng bộ logic thời gian chuẩn vào trang Chi tiết
            var today = DateOnly.FromDateTime(DateTime.Now);
            var currentTime = DateTime.Now.TimeOfDay;

            int caHienTai = 0;
            if (currentTime >= new TimeSpan(6, 45, 0) && currentTime <= new TimeSpan(9, 0, 0)) caHienTai = 1;
            else if (currentTime >= new TimeSpan(9, 20, 0) && currentTime <= new TimeSpan(11, 35, 0)) caHienTai = 2;
            else if (currentTime >= new TimeSpan(12, 30, 0) && currentTime <= new TimeSpan(14, 45, 0)) caHienTai = 3;
            else if (currentTime >= new TimeSpan(15, 5, 0) && currentTime <= new TimeSpan(17, 20, 0)) caHienTai = 4;
            else if (currentTime >= new TimeSpan(18, 0, 0) && currentTime <= new TimeSpan(20, 15, 0)) caHienTai = 5;

            if (phong.TrangThai != "Đang sửa chữa")
            {
                bool isOccupied = await _context.Phancongs.AnyAsync(p => p.PhongId == id && p.NgayThangNam.HasValue && p.NgayThangNam.Value == today && p.Ca == caHienTai);
                phong.TrangThai = isOccupied ? "Đang học" : "Trống";
            }

            return View(phong);
        }

        // GET: Admin/Phongs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Phongs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaPhong,TenPhong,LoaiPhong")] Phong phong)
        {
            // RÀNG BUỘC: Kiểm tra xem Mã phòng đã tồn tại trong hệ thống chưa
            if (await _context.Phongs.AnyAsync(p => p.MaPhong == phong.MaPhong))
            {
                ModelState.AddModelError("MaPhong", "Mã phòng này đã tồn tại trong hệ thống!");
            }

            // CHỐT CHẶN: Chỉ lưu vào DB nếu không có lỗi vi phạm
            if (ModelState.IsValid)
            {
                phong.TrangThai = "Trống"; // Mặc định khi tạo mới
                _context.Add(phong);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(phong);
        }

        // GET: Admin/Phongs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var phong = await _context.Phongs.FindAsync(id);
            if (phong == null) return NotFound();
            return View(phong);
        }

        // POST: Admin/Phongs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MaPhong,TenPhong,LoaiPhong,TrangThai")] Phong phong)
        {
            if (id != phong.Id) return NotFound();

            // RÀNG BUỘC (EDIT): Kiểm tra mã phòng trùng (loại trừ chính phòng đang sửa)
            if (await _context.Phongs.AnyAsync(p => p.MaPhong == phong.MaPhong && p.Id != phong.Id))
            {
                ModelState.AddModelError("MaPhong", "Mã phòng này đã tồn tại trong hệ thống!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(phong);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PhongExists(phong.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(phong);
        }

        // GET: Admin/Phongs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var phong = await _context.Phongs.FirstOrDefaultAsync(m => m.Id == id);
            if (phong == null) return NotFound();

            return View(phong);
        }

        // POST: Admin/Phongs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var phong = await _context.Phongs.FindAsync(id);
            if (phong != null)
            {
                _context.Phongs.Remove(phong);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PhongExists(int id)
        {
            return _context.Phongs.Any(e => e.Id == id);
        }
    }
}