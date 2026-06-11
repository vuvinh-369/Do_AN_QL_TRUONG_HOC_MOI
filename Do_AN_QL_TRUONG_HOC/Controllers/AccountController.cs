using Do_AN_QL_TRUONG_HOC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Do_AN_QL_TRUONG_HOC.Controllers
{
    public class AccountController : Controller
    {
        private readonly QlUniversityContext _context;

        public AccountController(QlUniversityContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. CHỨC NĂNG ĐĂNG NHẬP / ĐĂNG XUẤT
        // ==========================================

        [HttpGet]
        public IActionResult Login()
        {
            // Nếu người dùng đã đăng nhập rồi, tự động chuyển hướng về trang chủ của họ
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin")) return RedirectToAction("Index", "Home", new { area = "Admin" });
                if (User.IsInRole("GiangVien")) return RedirectToAction("Index", "Home", new { area = "GiangVien" });
                if (User.IsInRole("SinhVien")) return RedirectToAction("Index", "Home", new { area = "SinhVien" });
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var account = await _context.Taikhoans
                .FirstOrDefaultAsync(a => a.TenDangNhap == model.Username && a.MatKhau == model.Password);

            if (account != null)
            {
                if (account.TrangThaiTk == false)
                {
                    ModelState.AddModelError("", "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Quản trị viên!");
                    return View(model);
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, account.TenDangNhap),
                    new Claim(ClaimTypes.Role, account.VaiTro ?? "SinhVien")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                if (account.VaiTro == "Admin" || account.VaiTro == "Quản trị viên (Admin)") return RedirectToAction("Index", "Home", new { area = "Admin" });
                if (account.VaiTro == "GiangVien" || account.VaiTro == "Giảng viên") return RedirectToAction("Index", "Home", new { area = "GiangVien" });
                return RedirectToAction("Index", "Home", new { area = "SinhVien" });
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không chính xác!");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account", new { area = "" });
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // ==========================================
        // 2. CHỨC NĂNG QUÊN MẬT KHẨU (GỬI OTP)
        // ==========================================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập email!";
                return View();
            }

            // 1. Chuẩn hóa email nhập vào: bỏ khoảng trắng 2 đầu và đưa về chữ thường
            string inputEmail = email.Trim().ToLower();

            // 2. Tìm kiếm với điều kiện linh hoạt hơn
            // .Trim().ToLower() ở cả 2 vế để đảm bảo so sánh chính xác nhất
            var account = _context.Taikhoans.FirstOrDefault(t =>
                t.GmailTk != null &&
                t.GmailTk.Trim().ToLower() == inputEmail
            );

            if (account == null)
            {
                // Debug thử xem máy đang nhận cái gì (xem trong Output console của Visual Studio)
                System.Diagnostics.Debug.WriteLine($"Email nhập vào sau khi xử lý: '{inputEmail}'");

                ViewBag.Error = "Địa chỉ Email này không tồn tại trong hệ thống! (Vui lòng kiểm tra khoảng trắng thừa)";
                return View();
            }

            // --- Giữ nguyên logic cũ từ đây xuống ---
            string otp = new Random().Next(100000, 999999).ToString();

            // Gọi hàm gửi mail (đảm bảo hàm SendEmail đã sửa như hướng dẫn trước)
            bool isSendSuccess = SendEmail(account.GmailTk, otp);

            if (!isSendSuccess)
            {
                ViewBag.Error = "Lỗi khi gửi email. Vui lòng kiểm tra lại cấu hình SMTP!";
                return View();
            }

            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("ResetEmail", account.GmailTk); // Lưu email chuẩn từ DB

            return RedirectToAction("VerifyOTP");
        }
        [HttpGet]
        public IActionResult VerifyOTP()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("ResetEmail")))
                return RedirectToAction("ForgotPassword");

            return View();
        }

        [HttpPost]
        public IActionResult VerifyOTP(string otp)
        {
            string sessionOtp = HttpContext.Session.GetString("OTP");
            if (sessionOtp == otp)
            {
                return RedirectToAction("ResetPassword");
            }

            ViewBag.Error = "Mã OTP không chính xác hoặc đã hết hạn!";
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("ResetEmail")))
                return RedirectToAction("ForgotPassword");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string newPassword, string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            string email = HttpContext.Session.GetString("ResetEmail");
            var account = _context.Taikhoans.FirstOrDefault(t => t.GmailTk == email);

            if (account != null)
            {
                account.MatKhau = newPassword;
                _context.Update(account);
                await _context.SaveChangesAsync();

                // Dọn dẹp Session
                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("ResetEmail");

                TempData["SuccessMessage"] = "Khôi phục mật khẩu thành công! Vui lòng đăng nhập lại.";
                return RedirectToAction("Login");
            }

            return View();
        }

        // ==========================================
        // 3. HÀM HỖ TRỢ GỬI MAIL (SMTP GMAIL)
        // ==========================================
        private bool SendEmail(string toEmail, string otp)
        {
            try
            {
                // THAY THÔNG TIN CỦA BẠN VÀO ĐÂY
                string fromEmail = "hihisv7@gmail.com";
                string appPassword = "ubtm tixw taea efts"; // Mật khẩu 16 chữ cái viết liền

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail, appPassword)
                };

                using (var message = new MailMessage(new MailAddress(fromEmail, "EduManager System"), new MailAddress(toEmail)))
                {
                    message.Subject = "Mã Xác Nhận Khôi Phục Mật Khẩu (OTP)";
                    message.Body = $"<div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #ddd; border-radius: 10px; max-width: 500px;'>" +
                                   $"<h2 style='color: #4e73df; text-align: center;'>EDUMANAGER</h2>" +
                                   $"<p>Chào bạn,</p>" +
                                   $"<p>Hệ thống nhận được yêu cầu khôi phục mật khẩu từ tài khoản của bạn.</p>" +
                                   $"<p>Mã xác nhận (OTP) của bạn là:</p>" +
                                   $"<h1 style='color: #e74a3b; text-align: center; letter-spacing: 5px; background: #f8f9fa; padding: 10px; border-radius: 5px;'>{otp}</h1>" +
                                   $"<p><i>Mã này có hiệu lực trong vòng 5 phút. Vui lòng không chia sẻ cho bất kỳ ai!</i></p>" +
                                   $"</div>";
                    message.IsBodyHtml = true;

                    smtp.Send(message);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi gửi mail: " + ex.Message);
                return false;
            }
        }
    }
}