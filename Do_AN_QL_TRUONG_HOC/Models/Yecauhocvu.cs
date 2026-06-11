using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Yecauhocvu
{
    public int Id { get; set; }

    public string? LoaiYcHv { get; set; }

    public string? TieuDeYcHv { get; set; }

    public string? NoiDungYcHv { get; set; }

    public DateTime? NgayGuiYcHv { get; set; }

    public int? SinhVienId { get; set; }
    // BẠN HÃY THÊM 2 DÒNG NÀY VÀO ĐÂY:
    public int? TrangThai { get; set; }
    public string? PhanHoi { get; set; }
    public virtual Sinhvien? SinhVien { get; set; }
}
