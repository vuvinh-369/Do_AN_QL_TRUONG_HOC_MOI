using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Lophoc
{
    public int Id { get; set; }

    public string MaLop { get; set; } = null!;

    public string? TenLop { get; set; }

    public int? KhoaId { get; set; }

    public virtual Khoa? Khoa { get; set; }

    public virtual ICollection<Phancong> Phancongs { get; set; } = new List<Phancong>();

    public virtual ICollection<Sinhvien> Sinhviens { get; set; } = new List<Sinhvien>();
}
