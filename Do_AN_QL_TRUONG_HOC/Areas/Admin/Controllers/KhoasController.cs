using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")] // BẮT BUỘC ĐỂ CHẠY ĐÚNG TRONG KHU VỰC ADMIN
    public class KhoasController : Controller
    {
        private readonly QlUniversityContext _context;

        public KhoasController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Khoas
        public async Task<IActionResult> Index()
        {
            var danhSachKhoa = await _context.Khoas.ToListAsync();
            return View(danhSachKhoa);
        }

        // GET: Admin/Khoas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var khoa = await _context.Khoas.FirstOrDefaultAsync(m => m.Id == id);
            if (khoa == null) return NotFound();

            return View(khoa);
        }

        // GET: Admin/Khoas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Khoas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaKhoa,TenKhoa")] Khoa khoa)
        {
            // CHỐT RÀNG BUỘC: Kiểm tra mã khoa đã tồn tại chưa
            if (await _context.Khoas.AnyAsync(k => k.MaKhoa == khoa.MaKhoa))
            {
                ModelState.AddModelError("MaKhoa", "Mã khoa này đã tồn tại trong hệ thống!");
            }

            // Chỉ lưu vào Database khi không có lỗi (Mã khoa không trùng)
            if (ModelState.IsValid)
            {
                _context.Add(khoa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Trả về view và giữ nguyên dữ liệu nếu có lỗi
            return View(khoa);
        }

        // GET: Admin/Khoas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var khoa = await _context.Khoas.FindAsync(id);
            if (khoa == null) return NotFound();

            return View(khoa);
        }

        // POST: Admin/Khoas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaKhoa,TenKhoa")] Khoa khoa)
        {
            if (id != khoa.Id) return NotFound();

            // CHỐT RÀNG BUỘC: Kiểm tra mã khoa trùng (Loại trừ chính khoa đang sửa)
            if (await _context.Khoas.AnyAsync(k => k.MaKhoa == khoa.MaKhoa && k.Id != khoa.Id))
            {
                ModelState.AddModelError("MaKhoa", "Mã khoa này đã tồn tại trong hệ thống!");
            }

            // Chỉ cập nhật khi không có lỗi
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(khoa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KhoaExists(khoa.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(khoa);
        }

        // GET: Admin/Khoas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var khoa = await _context.Khoas.FirstOrDefaultAsync(m => m.Id == id);
            if (khoa == null) return NotFound();

            return View(khoa);
        }

        // POST: Admin/Khoas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var khoa = await _context.Khoas.FindAsync(id);
            if (khoa != null)
            {
                _context.Khoas.Remove(khoa);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool KhoaExists(int? id)
        {
            return _context.Khoas.Any(e => e.Id == id);
        }
    }
}