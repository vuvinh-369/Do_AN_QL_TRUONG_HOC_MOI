using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Giangvien
{
    public int Id { get; set; }

    public string MaGv { get; set; } = null!;

    public string? TenGv { get; set; }

    public DateOnly? NgaySinhGv { get; set; }

    public string? EmailGv { get; set; }

    public string? SdtGv { get; set; }

    public string? GtGv { get; set; }

    public string? DiaChiGv { get; set; }

    public int? KhoaId { get; set; }

    public int? TaiKhoanId { get; set; }

    public virtual Khoa? Khoa { get; set; }

    public virtual ICollection<Phancong> Phancongs { get; set; } = new List<Phancong>();

    public virtual Taikhoan? TaiKhoan { get; set; }
}
