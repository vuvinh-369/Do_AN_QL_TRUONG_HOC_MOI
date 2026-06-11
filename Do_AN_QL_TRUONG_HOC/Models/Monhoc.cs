using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Monhoc
{
    public int Id { get; set; }

    public string MaMon { get; set; } = null!;

    public string? TenMon { get; set; }

    public int? SoTinhChi { get; set; }

    public int? KhoaId { get; set; }

    public virtual ICollection<Ctdiem> Ctdiems { get; set; } = new List<Ctdiem>();

    public virtual Khoa? Khoa { get; set; }

    public virtual ICollection<Phancong> Phancongs { get; set; } = new List<Phancong>();
}
