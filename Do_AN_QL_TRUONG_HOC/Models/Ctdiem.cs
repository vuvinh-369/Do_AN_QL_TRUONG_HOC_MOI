using System;
using System.Collections.Generic;

namespace Do_AN_QL_TRUONG_HOC.Models
{
    public partial class Ctdiem
    {
        public int Id { get; set; }

        public int SinhVienId { get; set; }

        public int MonHocId { get; set; }

        // Cập nhật 3 đầu điểm mới theo SQL ban nãy
        public double? DiemQuaTrinh { get; set; }

        public double? DiemCuoiKy { get; set; }

        public double? DiemTb { get; set; }

        // Các thuộc tính quan hệ giữ nguyên
        public virtual Monhoc MonHoc { get; set; } = null!;

        public virtual Sinhvien SinhVien { get; set; } = null!;
    }
}