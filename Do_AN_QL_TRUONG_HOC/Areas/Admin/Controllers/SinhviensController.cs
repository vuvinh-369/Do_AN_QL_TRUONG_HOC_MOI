using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SinhviensController : Controller
    {
        private readonly QlUniversityContext _context;

        public SinhviensController(QlUniversityContext context)
        {
            _context = context;
        }

        // =======================================================
        // CẬP NHẬT HÀM INDEX: THÊM TÍNH NĂNG TÌM KIẾM
        // =======================================================
        public async Task<IActionResult> Index(string searchMaSV)
        {
            // 1. Tạo query cơ bản
            var query = _context.Sinhviens
                .Include(s => s.Lop)
                .Include(s => s.TaiKhoan)
                .AsQueryable();

            // 2. Lọc dữ liệu nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchMaSV))
            {
                query = query.Where(s => s.MaSv.ToLower().Contains(searchMaSV.ToLower()));

                // Giữ lại từ khóa để hiển thị trên thanh tìm kiếm
                ViewBag.CurrentSearch = searchMaSV;
            }

            // 3. Thực thi và trả về
            var result = await query.ToListAsync();
            return View(result);
        }

        // GET: Admin/Sinhviens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.Sinhviens
                .Include(s => s.Lop)
                    .ThenInclude(l => l.Khoa)
                .Include(s => s.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sinhvien == null) return NotFound();

            return View(sinhvien);
        }

        // GET: Admin/Sinhviens/Create
        public IActionResult Create()
        {
            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop");
            return View();
        }

        // POST: Admin/Sinhviens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaSv,TenSv,NgaySinhSv,GtSv,SdtSv,EmailSv,DiaChiSv,LopId")] Sinhvien sinhvien, string TenDangNhap)
        {
            // 1. Kiểm tra trùng Mã SV
            if (await _context.Sinhviens.AnyAsync(s => s.MaSv == sinhvien.MaSv))
                ModelState.AddModelError("MaSv", "Mã sinh viên đã tồn tại!");

            // 2. Kiểm tra trùng Email
            if (await _context.Sinhviens.AnyAsync(s => s.EmailSv == sinhvien.EmailSv))
                ModelState.AddModelError("EmailSv", "Email này đã được sử dụng!");

            // 3. Kiểm tra trùng Số điện thoại
            if (await _context.Sinhviens.AnyAsync(s => s.SdtSv == sinhvien.SdtSv))
                ModelState.AddModelError("SdtSv", "Số điện thoại này đã được sử dụng!");

            // 4. Kiểm tra trùng Tên Đăng Nhập
            if (await _context.Taikhoans.AnyAsync(t => t.TenDangNhap == TenDangNhap))
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại!");

            // CHỐT CHẶN: Chỉ lưu khi không có bất kỳ lỗi nào
            if (ModelState.IsValid)
            {
                Taikhoan tkMoi = new Taikhoan
                {
                    TenDangNhap = TenDangNhap,
                    MatKhau = "123456",
                    VaiTro = "SinhVien",
                    TrangThaiTk = true,
                    GmailTk = sinhvien.EmailSv
                };
                _context.Taikhoans.Add(tkMoi);
                await _context.SaveChangesAsync();

                sinhvien.TaiKhoanId = tkMoi.Id;
                _context.Sinhviens.Add(sinhvien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Gán lại ViewBag nếu có lỗi để Dropdown không bị trắng
            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
            return View(sinhvien);
        }

        // GET: Admin/Sinhviens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.Sinhviens.Include(s => s.TaiKhoan).FirstOrDefaultAsync(s => s.Id == id);
            if (sinhvien == null) return NotFound();

            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
            return View(sinhvien);
        }

        // POST: Admin/Sinhviens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaSv,TenSv,NgaySinhSv,GtSv,SdtSv,EmailSv,DiaChiSv,LopId,TaiKhoanId")] Sinhvien sinhvien)
        {
            if (id != sinhvien.Id) return NotFound();

            // 1. Kiểm tra trùng Mã SV (trừ chính nó)
            if (await _context.Sinhviens.AnyAsync(s => s.MaSv == sinhvien.MaSv && s.Id != sinhvien.Id))
                ModelState.AddModelError("MaSv", "Mã sinh viên đã tồn tại!");

            // 2. Kiểm tra trùng Email (trừ chính nó)
            if (await _context.Sinhviens.AnyAsync(s => s.EmailSv == sinhvien.EmailSv && s.Id != sinhvien.Id))
                ModelState.AddModelError("EmailSv", "Email này đã được sử dụng!");

            // 3. Kiểm tra trùng Số điện thoại (trừ chính nó)
            if (await _context.Sinhviens.AnyAsync(s => s.SdtSv == sinhvien.SdtSv && s.Id != sinhvien.Id))
                ModelState.AddModelError("SdtSv", "Số điện thoại này đã được sử dụng!");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sinhvien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SinhvienExists(sinhvien.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
            return View(sinhvien);
        }

        // GET: Admin/Sinhviens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.Sinhviens
                .Include(s => s.Lop)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sinhvien == null) return NotFound();

            return View(sinhvien);
        }

        // POST: Admin/Sinhviens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var sinhvien = await _context.Sinhviens.FindAsync(id);
            if (sinhvien != null)
            {
                _context.Sinhviens.Remove(sinhvien);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SinhvienExists(int? id)
        {
            return _context.Sinhviens.Any(e => e.Id == id);
        }
    }
}