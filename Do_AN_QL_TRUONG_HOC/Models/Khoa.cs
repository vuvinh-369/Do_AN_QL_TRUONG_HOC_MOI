using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Khoa
{
    public int Id { get; set; }

    public string MaKhoa { get; set; } = null!;

    public string TenKhoa { get; set; } = null!;

    public virtual ICollection<Giangvien> Giangviens { get; set; } = new List<Giangvien>();

    public virtual ICollection<Lophoc> Lophocs { get; set; } = new List<Lophoc>();

    public virtual ICollection<Monhoc> Monhocs { get; set; } = new List<Monhoc>();
}
