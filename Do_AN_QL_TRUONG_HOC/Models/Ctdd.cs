using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Ctdd
{
    public int Id { get; set; }

    public int? SinhVienId { get; set; }

    public int? DiemDanhId { get; set; }

    public DateOnly? NgayTao { get; set; }

    public DateOnly? NgayDd { get; set; }

    public string? TrangThai { get; set; }

    public virtual Diemdanh? DiemDanh { get; set; }

    public virtual Sinhvien? SinhVien { get; set; }
}
