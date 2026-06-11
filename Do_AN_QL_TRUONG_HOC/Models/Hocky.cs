using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Hocky
{
    public int Id { get; set; }

    public string MaHk { get; set; } = null!;
    // THÊM DÒNG NÀY VÀO:
    public string? TenHk { get; set; }
    public string? NamHoc { get; set; }

    public DateOnly? NgayBatDau { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public virtual ICollection<Phancong> Phancongs { get; set; } = new List<Phancong>();
}
