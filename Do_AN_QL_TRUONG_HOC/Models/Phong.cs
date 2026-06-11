using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Phong
{
    public int Id { get; set; }

    public string MaPhong { get; set; } = null!;

    public string? TenPhong { get; set; }

    public string? LoaiPhong { get; set; }
    public string? TrangThai { get; set; }
    public virtual ICollection<Phancong> Phancongs { get; set; } = new List<Phancong>();
}
