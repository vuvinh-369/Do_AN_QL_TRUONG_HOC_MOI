using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Sinhvien
{
    public int Id { get; set; }

    public string MaSv { get; set; } = null!;

    public string? TenSv { get; set; }

    public DateOnly? NgaySinhSv { get; set; }

    public string? GtSv { get; set; }

    public string? SdtSv { get; set; }

    public string? EmailSv { get; set; }

    public string? DiaChiSv { get; set; }

    public int? LopId { get; set; }

    public int? TaiKhoanId { get; set; }

    public virtual ICollection<Ctdd> Ctdds { get; set; } = new List<Ctdd>();

    public virtual ICollection<Ctdiem> Ctdiems { get; set; } = new List<Ctdiem>();

    public virtual Lophoc? Lop { get; set; }

    public virtual Taikhoan? TaiKhoan { get; set; }

    public virtual ICollection<Yecauhocvu> Yecauhocvus { get; set; } = new List<Yecauhocvu>();
}
