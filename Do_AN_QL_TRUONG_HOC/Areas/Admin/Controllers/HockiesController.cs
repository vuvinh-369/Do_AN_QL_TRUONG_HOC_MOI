using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HockiesController : Controller
    {
        private readonly QlUniversityContext _context;

        public HockiesController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Hockies
        public async Task<IActionResult> Index()
        {
            // Sắp xếp theo ngày bắt đầu giảm dần
            var hockies = await _context.Hockies.OrderByDescending(h => h.NgayBatDau).ToListAsync();
            return View(hockies);
        }

        // GET: Admin/Hockies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hocky = await _context.Hockies.FirstOrDefaultAsync(m => m.Id == id);
            if (hocky == null) return NotFound();

            return View(hocky);
        }

        // GET: Admin/Hockies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Hockies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaHk,TenHk,NamHoc,NgayBatDau,NgayKetThuc")] Hocky hocky)
        {
            // RÀNG BUỘC 1: Mã học kỳ độc nhất (Không được phép trùng bất kỳ đâu)
            if (await _context.Hockies.AnyAsync(h => h.MaHk == hocky.MaHk))
            {
                ModelState.AddModelError("MaHk", "Mã học kỳ này đã tồn tại trong hệ thống!");
            }

            // RÀNG BUỘC 2: Cặp (Tên Học Kỳ + Năm Học) không được phép trùng cùng lúc
            bool isDuplicateTenVaNam = await _context.Hockies.AnyAsync(h => h.TenHk == hocky.TenHk && h.NamHoc == hocky.NamHoc);
            if (isDuplicateTenVaNam)
            {
                // Báo lỗi ngay dưới ô Tên học kỳ để người dùng dễ thấy
                ModelState.AddModelError("TenHk", $"'{hocky.TenHk}' của năm học '{hocky.NamHoc}' đã tồn tại!");
            }

            // CHỐT CHẶN: Chỉ lưu vào CSDL khi không vi phạm lỗi nào
            if (ModelState.IsValid)
            {
                _context.Add(hocky);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Trả lại View, giữ nguyên chữ đã nhập và hiện thông báo lỗi
            return View(hocky);
        }

        // GET: Admin/Hockies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hocky = await _context.Hockies.FindAsync(id);
            if (hocky == null) return NotFound();
            return View(hocky);
        }

        // POST: Admin/Hockies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaHk,TenHk,NamHoc,NgayBatDau,NgayKetThuc")] Hocky hocky)
        {
            if (id != hocky.Id) return NotFound();

            // RÀNG BUỘC 1 (EDIT): Mã học kỳ không được trùng (loại trừ chính nó)
            if (await _context.Hockies.AnyAsync(h => h.MaHk == hocky.MaHk && h.Id != hocky.Id))
            {
                ModelState.AddModelError("MaHk", "Mã học kỳ này đã tồn tại trong hệ thống!");
            }

            // RÀNG BUỘC 2 (EDIT): Cặp (Tên Học Kỳ + Năm Học) không được trùng cùng lúc (loại trừ chính nó)
            bool isDuplicateTenVaNam = await _context.Hockies.AnyAsync(h => h.TenHk == hocky.TenHk && h.NamHoc == hocky.NamHoc && h.Id != hocky.Id);
            if (isDuplicateTenVaNam)
            {
                ModelState.AddModelError("TenHk", $"'{hocky.TenHk}' của năm học '{hocky.NamHoc}' đã tồn tại!");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hocky);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HockyExists(hocky.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(hocky);
        }

        // GET: Admin/Hockies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hocky = await _context.Hockies.FirstOrDefaultAsync(m => m.Id == id);
            if (hocky == null) return NotFound();

            return View(hocky);
        }

        // POST: Admin/Hockies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var hocky = await _context.Hockies.FindAsync(id);
            if (hocky != null)
            {
                _context.Hockies.Remove(hocky);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HockyExists(int? id)
        {
            return _context.Hockies.Any(e => e.Id == id);
        }
    }
}