using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GiangviensController : Controller
    {
        private readonly QlUniversityContext _context;

        public GiangviensController(QlUniversityContext context)
        {
            _context = context;
        }

        // =======================================================
        // CẬP NHẬT HÀM INDEX: THÊM TÍNH NĂNG TÌM KIẾM THEO MÃ GV
        // =======================================================
        public async Task<IActionResult> Index(string searchMaGV)
        {
            // 1. Tạo query cơ bản lấy danh sách giảng viên kèm Khoa và Tài khoản
            var query = _context.Giangviens
                .Include(g => g.Khoa)
                .Include(g => g.TaiKhoan)
                .AsQueryable();

            // 2. Lọc dữ liệu nếu người dùng nhập từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchMaGV))
            {
                // Tìm kiếm không phân biệt chữ hoa/thường
                query = query.Where(g => g.MaGv.ToLower().Contains(searchMaGV.ToLower()));

                // Giữ lại từ khóa để hiển thị trên thanh tìm kiếm
                ViewBag.CurrentSearch = searchMaGV;
            }

            // 3. Thực thi và trả về View
            var result = await query.ToListAsync();
            return View(result);
        }

        // GET: Admin/Giangviens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var giangvien = await _context.Giangviens
                .Include(g => g.Khoa)
                .Include(g => g.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (giangvien == null) return NotFound();

            return View(giangvien);
        }

        // GET: Admin/Giangviens/Create
        public IActionResult Create()
        {
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa");
            return View();
        }

        // POST: Admin/Giangviens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaGv,TenGv,NgaySinhGv,EmailGv,SdtGv,GtGv,DiaChiGv,KhoaId")] Giangvien giangvien, string TenDangNhap)
        {
            // 1. Kiểm tra trùng Mã Giảng Viên
            if (await _context.Giangviens.AnyAsync(g => g.MaGv == giangvien.MaGv))
                ModelState.AddModelError("MaGv", "Mã giảng viên này đã tồn tại trong hệ thống!");

            // 2. Kiểm tra trùng Email
            if (await _context.Giangviens.AnyAsync(g => g.EmailGv == giangvien.EmailGv))
                ModelState.AddModelError("EmailGv", "Email này đã được sử dụng!");

            // 3. Kiểm tra trùng Số điện thoại
            if (await _context.Giangviens.AnyAsync(g => g.SdtGv == giangvien.SdtGv))
                ModelState.AddModelError("SdtGv", "Số điện thoại này đã được sử dụng!");

            // 4. Kiểm tra trùng Tên Đăng Nhập
            if (await _context.Taikhoans.AnyAsync(t => t.TenDangNhap == TenDangNhap))
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại!");

            // CHỐT CHẶN: Chỉ khi không có lỗi nào mới được chạy code lưu
            if (ModelState.IsValid)
            {
                Taikhoan tkMoi = new Taikhoan
                {
                    TenDangNhap = TenDangNhap,
                    MatKhau = "123456",
                    VaiTro = "GiangVien",
                    TrangThaiTk = true,
                    GmailTk = giangvien.EmailGv
                };
                _context.Taikhoans.Add(tkMoi);
                await _context.SaveChangesAsync();

                giangvien.TaiKhoanId = tkMoi.Id;
                _context.Giangviens.Add(giangvien);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Gán lại ViewBag nếu có lỗi để Dropdown không bị trắng
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
            return View(giangvien);
        }

        // GET: Admin/Giangviens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var giangvien = await _context.Giangviens.Include(g => g.TaiKhoan).FirstOrDefaultAsync(g => g.Id == id);
            if (giangvien == null) return NotFound();

            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
            return View(giangvien);
        }

        // POST: Admin/Giangviens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaGv,TenGv,NgaySinhGv,EmailGv,SdtGv,GtGv,DiaChiGv,KhoaId,TaiKhoanId")] Giangvien giangvien)
        {
            if (id != giangvien.Id) return NotFound();

            // 1. Kiểm tra trùng Mã GV (trừ chính nó)
            if (await _context.Giangviens.AnyAsync(g => g.MaGv == giangvien.MaGv && g.Id != giangvien.Id))
                ModelState.AddModelError("MaGv", "Mã giảng viên này đã tồn tại!");

            // 2. Kiểm tra trùng Email (trừ chính nó)
            if (await _context.Giangviens.AnyAsync(g => g.EmailGv == giangvien.EmailGv && g.Id != giangvien.Id))
                ModelState.AddModelError("EmailGv", "Email này đã được sử dụng!");

            // 3. Kiểm tra trùng Số điện thoại (trừ chính nó)
            if (await _context.Giangviens.AnyAsync(g => g.SdtGv == giangvien.SdtGv && g.Id != giangvien.Id))
                ModelState.AddModelError("SdtGv", "Số điện thoại này đã được sử dụng!");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(giangvien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GiangvienExists(giangvien.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
            return View(giangvien);
        }

        // GET: Admin/Giangviens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var giangvien = await _context.Giangviens
                .Include(g => g.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (giangvien == null) return NotFound();

            return View(giangvien);
        }

        // POST: Admin/Giangviens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var giangvien = await _context.Giangviens.FindAsync(id);
            if (giangvien != null)
            {
                _context.Giangviens.Remove(giangvien);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GiangvienExists(int? id)
        {
            return _context.Giangviens.Any(e => e.Id == id);
        }
    }
}