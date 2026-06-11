using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.GiangVien.Controllers
{
    [Area("GiangVien")]
    [Authorize(Roles = "GiangVien")]
    public class CtdiemsController : Controller
    {
        private readonly QlUniversityContext _context;
        public CtdiemsController(QlUniversityContext context) => _context = context;

        // Trang hiển thị danh sách lớp phụ trách
        public async Task<IActionResult> Index()
        {
            var username = User.Identity?.Name;
            var account = await _context.Taikhoans.Include(t => t.Giangviens).FirstOrDefaultAsync(t => t.TenDangNhap == username);
            var gv = account?.Giangviens.FirstOrDefault();

            var data = await _context.Phancongs
                .Include(p => p.Lop).Include(p => p.MonHoc)
                .Where(p => p.GiangVienId == gv.Id)
                .GroupBy(p => new { p.LopId, p.MonHocId })
                .Select(g => g.FirstOrDefault())
                .ToListAsync();

            return View(data);
        }

        // Trang nhập điểm chi tiết
        public async Task<IActionResult> NhapDiem(int lopId, int monHocId)
        {
            var lop = await _context.Lophocs.FindAsync(lopId);
            var mon = await _context.Monhocs.FindAsync(monHocId);
            var svList = await _context.Sinhviens.Where(s => s.LopId == lopId).OrderBy(s => s.MaSv).ToListAsync();
            var bangDiem = await _context.Ctdiems.Where(d => d.MonHocId == monHocId).ToDictionaryAsync(d => d.SinhVienId);

            ViewBag.Lop = lop;
            ViewBag.MonHoc = mon;
            ViewBag.BangDiem = bangDiem;
            return View(svList);
        }

        // Lưu bảng điểm
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> LuuBangDiem(int lopId, int monHocId, IFormCollection form)
        {
            var svIds = form["SinhVienId"].Select(int.Parse).ToList();
            foreach (var svId in svIds)
            {
                double? qt = string.IsNullOrEmpty(form[$"DiemQt_{svId}"]) ? null : double.Parse(form[$"DiemQt_{svId}"]);
                double? ck = string.IsNullOrEmpty(form[$"DiemCk_{svId}"]) ? null : double.Parse(form[$"DiemCk_{svId}"]);

                if ((qt.HasValue && (qt < 0 || qt > 10)) || (ck.HasValue && (ck < 0 || ck > 10)))
                {
                    TempData["Error"] = "Điểm phải nằm trong khoảng 0 - 10!";
                    return RedirectToAction("NhapDiem", new { lopId, monHocId });
                }

                double? tb = (qt.HasValue && ck.HasValue) ? Math.Round((qt.Value * 0.4) + (ck.Value * 0.6), 1) : null;

                var diem = await _context.Ctdiems.FirstOrDefaultAsync(d => d.SinhVienId == svId && d.MonHocId == monHocId);
                if (diem != null)
                {
                    if (!qt.HasValue && !ck.HasValue) _context.Ctdiems.Remove(diem);
                    else { diem.DiemQuaTrinh = qt; diem.DiemCuoiKy = ck; diem.DiemTb = tb; _context.Update(diem); }
                }
                else if (qt.HasValue || ck.HasValue)
                {
                    _context.Ctdiems.Add(new Ctdiem { SinhVienId = svId, MonHocId = monHocId, DiemQuaTrinh = qt, DiemCuoiKy = ck, DiemTb = tb });
                }
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Lưu bảng điểm thành công!";
            return RedirectToAction("NhapDiem", new { lopId, monHocId });
        }
    }
}