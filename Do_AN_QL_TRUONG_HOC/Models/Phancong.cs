using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class Phancong
{
    public int Id { get; set; }

    public DateOnly? NgayThangNam { get; set; }

    public string? Thu { get; set; }

    public int? Ca { get; set; }

    public string? Tiet { get; set; }

    public int? GiangVienId { get; set; }

    public int? MonHocId { get; set; }

    public int? LopId { get; set; }

    public int? HocKyId { get; set; }

    public int? PhongId { get; set; }

    public int? DiemDanhId { get; set; }

    public virtual Diemdanh? DiemDanh { get; set; }

    public virtual Giangvien? GiangVien { get; set; }

    public virtual Hocky? HocKy { get; set; }

    public virtual Lophoc? Lop { get; set; }

    public virtual Monhoc? MonHoc { get; set; }

    public virtual Phong? Phong { get; set; }
}
