using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Areas.SinhVien.Controllers
{
    [Area("SinhVien")]
    [Authorize(Roles = "SinhVien")]
    public class ThoiKhoaBieuController : Controller
    {
        private readonly QlUniversityContext _context;
        public ThoiKhoaBieuController(QlUniversityContext context) => _context = context;

        public async Task<IActionResult> Index(string week)
        {
            var username = User.Identity?.Name;

            var account = await _context.Taikhoans
                .Include(t => t.Sinhviens)
                .FirstOrDefaultAsync(t => t.TenDangNhap == username);

            var sinhVien = account?.Sinhviens.FirstOrDefault();

            if (sinhVien == null || sinhVien.LopId == null)
                return Content("Lỗi: Tài khoản chưa được liên kết với lớp học!");

            // Lấy Phân công: Include cả Môn học, Phòng, Giảng viên
            var allLichHoc = await _context.Phancongs
                .Include(p => p.MonHoc)
                .Include(p => p.Phong)
                .Include(p => p.HocKy)
                .Include(p => p.GiangVien)
                .Where(p => p.LopId == sinhVien.LopId) // LỌC CHUẨN XÁC THEO LỚP
                .ToListAsync();

            var distinctWeeks = allLichHoc
                .Where(p => p.NgayThangNam.HasValue)
                .Select(p => {
                    var d = p.NgayThangNam.Value;
                    return d.AddDays(-1 * ((7 + (d.DayOfWeek - DayOfWeek.Monday)) % 7));
                }).Distinct().OrderBy(w => w).ToList();

            var today = DateOnly.FromDateTime(DateTime.Now);
            var thisWeekMonday = today.AddDays(-1 * ((7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7));

            DateOnly startOfWeek = !string.IsNullOrEmpty(week) ? DateOnly.Parse(week) :
                                   (distinctWeeks.Contains(thisWeekMonday) ? thisWeekMonday :
                                   (distinctWeeks.Any() ? distinctWeeks.First() : thisWeekMonday));

            DateOnly endOfWeek = startOfWeek.AddDays(6);

            if (!distinctWeeks.Contains(startOfWeek))
            {
                distinctWeeks.Add(startOfWeek);
                distinctWeeks = distinctWeeks.OrderBy(w => w).ToList();
            }

            var lichHocTrongTuan = allLichHoc.Where(p => p.NgayThangNam >= startOfWeek && p.NgayThangNam <= endOfWeek).ToList();

            ViewBag.WeekList = distinctWeeks.Select(monday => new SelectListItem
            {
                Text = $"Từ ngày {monday:dd/MM/yyyy} đến {monday.AddDays(6):dd/MM/yyyy}",
                Value = monday.ToString("yyyy-MM-dd"),
                Selected = (monday == startOfWeek)
            }).ToList();

            ViewBag.StartOfWeek = startOfWeek;

            return View(lichHocTrongTuan);
        }
    }
}