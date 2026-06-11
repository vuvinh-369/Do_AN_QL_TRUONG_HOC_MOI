using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Taikhoan
{
    public int Id { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string? GmailTk { get; set; }

    public string? VaiTro { get; set; }

    public bool? TrangThaiTk { get; set; }

    public virtual ICollection<Giangvien> Giangviens { get; set; } = new List<Giangvien>();

    public virtual ICollection<Sinhvien> Sinhviens { get; set; } = new List<Sinhvien>();

    public virtual ICollection<Thongbao> Thongbaos { get; set; } = new List<Thongbao>();
}
