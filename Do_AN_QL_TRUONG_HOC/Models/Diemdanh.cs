using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Diemdanh
{
    public int Id { get; set; }

    public string MaDd { get; set; } = null!;

    public DateOnly? NgayDd { get; set; }

    public string? TrangThai { get; set; }

    public virtual ICollection<Ctdd> Ctdds { get; set; } = new List<Ctdd>();

    public virtual ICollection<Phancong> Phancongs { get; set; } = new List<Phancong>();
}
