using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Areas.GiangVien.Controllers
{
    [Area("GiangVien")]
    [Authorize(Roles = "GiangVien")]
    public class PhancongsController : Controller
    {
        private readonly QlUniversityContext _context;

        public PhancongsController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: /GiangVien/Phancongs/LichDayCuaToi
        public async Task<IActionResult> LichDayCuaToi(string week)
        {
            var username = User.Identity?.Name;

            // 1. Tìm thông tin giảng viên đang đăng nhập
            var account = await _context.Taikhoans
                .Include(t => t.Giangviens)
                .FirstOrDefaultAsync(t => t.TenDangNhap == username);

            var giangVien = account?.Giangviens.FirstOrDefault();

            if (giangVien == null)
            {
                return Content("Lỗi: Tài khoản chưa được liên kết với hồ sơ Giảng viên!");
            }

            // 2. Lấy TOÀN BỘ lịch dạy từ trước đến nay của giảng viên này
            var allLichDay = await _context.Phancongs
                .Include(p => p.MonHoc)
                .Include(p => p.Lop)
                .Include(p => p.HocKy)
                .Include(p => p.Phong)
                .Where(p => p.GiangVienId == giangVien.Id)
                .ToListAsync();

            // ===================================================================
            // THUẬT TOÁN ĐỘNG: TỰ TÌM CÁC TUẦN THỰC TẾ CÓ LỊCH DẠY (DISTINCT WEEKS)
            // ===================================================================
            var distinctWeeks = allLichDay
                .Where(p => p.NgayThangNam.HasValue)
                .Select(p => {
                    var d = p.NgayThangNam.Value;
                    // Quy đổi ngày bất kỳ về ngày Thứ 2 của tuần đó
                    int diff = (7 + (d.DayOfWeek - DayOfWeek.Monday)) % 7;
                    return d.AddDays(-1 * diff);
                })
                .Distinct() // Lọc trùng: Nhiều ngày chung 1 tuần thì chỉ lấy 1 ngày Thứ 2 đại diện
                .OrderBy(w => w) // Sắp xếp tuần từ cũ đến mới
                .ToList();

            // 3. Xác định tuần cần hiển thị hiện tại trên Ma trận
            var today = DateOnly.FromDateTime(DateTime.Now);
            int todayDiff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            var thisWeekMonday = today.AddDays(-1 * todayDiff); // Ngày thứ 2 của tuần này ngoài đời thực

            DateOnly startOfWeek;
            if (!string.IsNullOrEmpty(week))
            {
                // Nếu click chọn tuần từ dropdown
                startOfWeek = DateOnly.Parse(week);
            }
            else
            {
                // Mặc định khi mới vào trang: 
                // Nếu tuần này có lịch dạy -> Ưu tiên hiện tuần này.
                // Nếu tuần này rảnh -> Hiện tuần đầu tiên sắp tới có lịch dạy.
                // Nếu trống lịch hoàn toàn từ trước đến nay -> Hiện tuần này làm mặc định trống.
                if (distinctWeeks.Contains(thisWeekMonday))
                {
                    startOfWeek = thisWeekMonday;
                }
                else if (distinctWeeks.Any())
                {
                    startOfWeek = distinctWeeks.First();
                }
                else
                {
                    startOfWeek = thisWeekMonday;
                }
            }
            DateOnly endOfWeek = startOfWeek.AddDays(6);

            // Đảm bảo tuần đang xem luôn xuất hiện trong danh sách dropdown (tránh lỗi giao diện)
            if (!distinctWeeks.Contains(startOfWeek))
            {
                distinctWeeks.Add(startOfWeek);
                distinctWeeks = distinctWeeks.OrderBy(w => w).ToList();
            }

            // 4. Lọc ra danh sách lịch dạy CHỈ nằm trong tuần đang xem để đổ lên Ma trận lưới
            var lichDayTrongTuan = allLichDay
                .Where(p => p.NgayThangNam >= startOfWeek && p.NgayThangNam <= endOfWeek)
                .ToList();

            // 5. Nạp danh sách các tuần thực tế vào Dropdown ViewBag
            var listWeeks = new List<SelectListItem>();
            foreach (var monday in distinctWeeks)
            {
                var sunday = monday.AddDays(6);
                string text = $"Từ ngày {monday:dd/MM/yyyy} đến {sunday:dd/MM/yyyy}";
                string val = monday.ToString("yyyy-MM-dd");

                listWeeks.Add(new SelectListItem
                {
                    Text = text,
                    Value = val,
                    Selected = (monday == startOfWeek)
                });
            }

            ViewBag.WeekList = listWeeks;
            ViewBag.StartOfWeek = startOfWeek;
            ViewBag.EndOfWeek = endOfWeek;

            return View(lichDayTrongTuan);
        }
    }
}