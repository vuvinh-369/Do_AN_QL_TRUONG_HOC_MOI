using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LophocsController : Controller
    {
        private readonly QlUniversityContext _context;

        public LophocsController(QlUniversityContext context)
        {
            _context = context;
        }

        // =======================================================
        // CẬP NHẬT HÀM INDEX: THÊM TÍNH NĂNG TÌM KIẾM THEO MÃ LỚP
        // =======================================================
        public async Task<IActionResult> Index(string searchMaLop)
        {
            // 1. Dùng Include để lấy được thông tin của Khoa
            var query = _context.Lophocs.Include(l => l.Khoa).AsQueryable();

            // 2. Lọc dữ liệu nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchMaLop))
            {
                query = query.Where(l => l.MaLop.ToLower().Contains(searchMaLop.ToLower()));

                // Giữ lại từ khóa hiển thị trên ô tìm kiếm
                ViewBag.CurrentSearch = searchMaLop;
            }

            // 3. Thực thi truy vấn
            var result = await query.ToListAsync();
            return View(result);
        }

        // GET: Admin/Lophocs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var lophoc = await _context.Lophocs
                .Include(l => l.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lophoc == null) return NotFound();

            return View(lophoc);
        }

        // GET: Admin/Lophocs/Create
        public IActionResult Create()
        {
            // Đổ danh sách Khoa ra Dropdown (Lưu Id, Hiển thị MaKhoa)
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa");
            return View();
        }

        // POST: Admin/Lophocs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaLop,TenLop,KhoaId")] Lophoc lophoc)
        {
            // RÀNG BUỘC: Kiểm tra mã lớp đã tồn tại chưa
            if (await _context.Lophocs.AnyAsync(l => l.MaLop == lophoc.MaLop))
            {
                ModelState.AddModelError("MaLop", "Mã lớp học này đã tồn tại trong hệ thống!");
            }

            // CHỐT CHẶN: Chỉ khi không có lỗi nào mới được lưu vào DB
            if (ModelState.IsValid)
            {
                _context.Add(lophoc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi, gán lại ViewBag để Dropdown không bị trống và trả về View cùng dữ liệu cũ
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa", lophoc.KhoaId);
            return View(lophoc);
        }

        // GET: Admin/Lophocs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var lophoc = await _context.Lophocs.FindAsync(id);
            if (lophoc == null) return NotFound();

            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa", lophoc.KhoaId);
            return View(lophoc);
        }

        // POST: Admin/Lophocs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaLop,TenLop,KhoaId")] Lophoc lophoc)
        {
            if (id != lophoc.Id) return NotFound();

            // RÀNG BUỘC: Kiểm tra mã lớp trùng (Loại trừ chính cái lớp đang sửa)
            if (await _context.Lophocs.AnyAsync(l => l.MaLop == lophoc.MaLop && l.Id != lophoc.Id))
            {
                ModelState.AddModelError("MaLop", "Mã lớp học này đã tồn tại trong hệ thống!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lophoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LophocExists(lophoc.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi, gán lại ViewBag và trả về View
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa", lophoc.KhoaId);
            return View(lophoc);
        }

        // GET: Admin/Lophocs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var lophoc = await _context.Lophocs
                .Include(l => l.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lophoc == null) return NotFound();

            return View(lophoc);
        }

        // POST: Admin/Lophocs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var lophoc = await _context.Lophocs.FindAsync(id);
            if (lophoc != null)
            {
                _context.Lophocs.Remove(lophoc);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LophocExists(int? id)
        {
            return _context.Lophocs.Any(e => e.Id == id);
        }
    }
}