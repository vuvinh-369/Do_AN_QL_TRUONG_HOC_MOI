using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Thongbao
{
    public int Id { get; set; }

    public string? LoaiTb { get; set; }

    public string? TieuDeTb { get; set; }

    public string? NoiDungTb { get; set; }

    public DateTime? ThoiGianGuiTb { get; set; }

    public int? TaiKhoanId { get; set; }

    public virtual Taikhoan? TaiKhoan { get; set; }
}
