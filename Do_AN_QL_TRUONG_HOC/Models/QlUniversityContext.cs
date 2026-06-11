using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Do_AN_QL_TRUONG_HOC.Models;

public partial class QlUniversityContext : DbContext
{
    public QlUniversityContext()
    {
    }

    public QlUniversityContext(DbContextOptions<QlUniversityContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ctdd> Ctdds { get; set; }

    public virtual DbSet<Ctdiem> Ctdiems { get; set; }

    public virtual DbSet<Diemdanh> Diemdanhs { get; set; }

    public virtual DbSet<Giangvien> Giangviens { get; set; }

    public virtual DbSet<Hocky> Hockies { get; set; }

    public virtual DbSet<Khoa> Khoas { get; set; }

    public virtual DbSet<Lophoc> Lophocs { get; set; }

    public virtual DbSet<Monhoc> Monhocs { get; set; }

    public virtual DbSet<Phancong> Phancongs { get; set; }

    public virtual DbSet<Phong> Phongs { get; set; }

    public virtual DbSet<Sinhvien> Sinhviens { get; set; }

    public virtual DbSet<Taikhoan> Taikhoans { get; set; }

    public virtual DbSet<Thongbao> Thongbaos { get; set; }

    public virtual DbSet<Yecauhocvu> Yecauhocvus { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost,1234;Database=QL_UNIVERSITY; User Id=VKIT_HUTECH; Password=123; Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ctdd>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CTDD__3214EC078924E69F");

            entity.ToTable("CTDD");

            entity.HasIndex(e => new { e.SinhVienId, e.DiemDanhId, e.NgayTao }, "UQ__CTDD__D8E26B8DC50F4709").IsUnique();

            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.DiemDanh).WithMany(p => p.Ctdds)
                .HasForeignKey(d => d.DiemDanhId)
                .HasConstraintName("FK__CTDD__DiemDanhId__6B24EA82");

            entity.HasOne(d => d.SinhVien).WithMany(p => p.Ctdds)
                .HasForeignKey(d => d.SinhVienId)
                .HasConstraintName("FK__CTDD__SinhVienId__6A30C649");
        });

        modelBuilder.Entity<Ctdiem>(entity =>
        {
            entity.ToTable("CTDiem");

            // Ràng buộc Unique cho cặp SinhVienId và MonHocId
            entity.HasIndex(e => new { e.SinhVienId, e.MonHocId }, "UQ__CTDiem__SinhVien_MonHoc").IsUnique();

            entity.Property(e => e.DiemCuoiKy).HasColumnName("DiemCuoiKy");
            entity.Property(e => e.DiemQuaTrinh).HasColumnName("DiemQuaTrinh");
            entity.Property(e => e.DiemTb).HasColumnName("DiemTB"); // Khớp với chữ viết hoa trong SQL

            // Cấu hình các mối quan hệ khóa ngoại (Foreign Key)
            entity.HasOne(d => d.MonHoc)
                .WithMany(p => p.Ctdiems)
                .HasForeignKey(d => d.MonHocId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.SinhVien)
                .WithMany(p => p.Ctdiems)
                .HasForeignKey(d => d.SinhVienId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Diemdanh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DIEMDANH__3214EC0736929001");

            entity.ToTable("DIEMDANH");

            entity.HasIndex(e => e.MaDd, "UQ__DIEMDANH__272586442B94DDB2").IsUnique();

            entity.Property(e => e.MaDd).HasMaxLength(20);
            entity.Property(e => e.TrangThai).HasMaxLength(50);
        });

        modelBuilder.Entity<Giangvien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GIANGVIE__3214EC0731AF8094");

            entity.ToTable("GIANGVIEN");

            entity.HasIndex(e => e.MaGv, "UQ__GIANGVIE__2725AED278AD17EC").IsUnique();

            entity.Property(e => e.DiaChiGv).HasMaxLength(255);
            entity.Property(e => e.EmailGv)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GtGv).HasMaxLength(10);
            entity.Property(e => e.MaGv).HasMaxLength(20);
            entity.Property(e => e.SdtGv)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenGv).HasMaxLength(100);

            entity.HasOne(d => d.Khoa).WithMany(p => p.Giangviens)
                .HasForeignKey(d => d.KhoaId)
                .HasConstraintName("FK__GIANGVIEN__KhoaI__5165187F");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.Giangviens)
                .HasForeignKey(d => d.TaiKhoanId)
                .HasConstraintName("FK__GIANGVIEN__TaiKh__52593CB8");
        });

        modelBuilder.Entity<Hocky>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HOCKY__3214EC070D2C46DE");

            entity.ToTable("HOCKY");

            entity.HasIndex(e => e.MaHk, "UQ__HOCKY__2725A6C64F368E00").IsUnique();

            entity.Property(e => e.MaHk).HasMaxLength(20);
            entity.Property(e => e.NamHoc)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Khoa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KHOA__3214EC070FB2BE94");

            entity.ToTable("KHOA");

            entity.HasIndex(e => e.MaKhoa, "UQ__KHOA__653904043D527227").IsUnique();

            entity.Property(e => e.MaKhoa).HasMaxLength(20);
            entity.Property(e => e.TenKhoa).HasMaxLength(100);
        });

        modelBuilder.Entity<Lophoc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LOPHOC__3214EC0706CCEA48");

            entity.ToTable("LOPHOC");

            entity.HasIndex(e => e.MaLop, "UQ__LOPHOC__3B98D2725100D7FC").IsUnique();

            entity.Property(e => e.MaLop).HasMaxLength(20);
            entity.Property(e => e.TenLop).HasMaxLength(100);

            entity.HasOne(d => d.Khoa).WithMany(p => p.Lophocs)
                .HasForeignKey(d => d.KhoaId)
                .HasConstraintName("FK__LOPHOC__KhoaId__46E78A0C");
        });

        modelBuilder.Entity<Monhoc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MONHOC__3214EC07065B249D");

            entity.ToTable("MONHOC");

            entity.HasIndex(e => e.MaMon, "UQ__MONHOC__3A5B29A97484A394").IsUnique();

            entity.Property(e => e.MaMon).HasMaxLength(20);
            entity.Property(e => e.TenMon).HasMaxLength(100);

            entity.HasOne(d => d.Khoa).WithMany(p => p.Monhocs)
                .HasForeignKey(d => d.KhoaId)
                .HasConstraintName("FK__MONHOC__KhoaId__4AB81AF0");
        });

        modelBuilder.Entity<Phancong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PHANCONG__3214EC0796C072E6");

            entity.ToTable("PHANCONG");

            entity.Property(e => e.Thu).HasMaxLength(20);
            entity.Property(e => e.Tiet)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.DiemDanh).WithMany(p => p.Phancongs)
                .HasForeignKey(d => d.DiemDanhId)
                .HasConstraintName("FK__PHANCONG__DiemDa__5EBF139D");

            entity.HasOne(d => d.GiangVien).WithMany(p => p.Phancongs)
                .HasForeignKey(d => d.GiangVienId)
                .HasConstraintName("FK__PHANCONG__GiangV__59FA5E80");

            entity.HasOne(d => d.HocKy).WithMany(p => p.Phancongs)
                .HasForeignKey(d => d.HocKyId)
                .HasConstraintName("FK__PHANCONG__HocKyI__5CD6CB2B");

            entity.HasOne(d => d.Lop).WithMany(p => p.Phancongs)
                .HasForeignKey(d => d.LopId)
                .HasConstraintName("FK__PHANCONG__LopId__5BE2A6F2");

            entity.HasOne(d => d.MonHoc).WithMany(p => p.Phancongs)
                .HasForeignKey(d => d.MonHocId)
                .HasConstraintName("FK__PHANCONG__MonHoc__5AEE82B9");

            entity.HasOne(d => d.Phong).WithMany(p => p.Phancongs)
                .HasForeignKey(d => d.PhongId)
                .HasConstraintName("FK__PHANCONG__PhongI__5DCAEF64");
        });

        modelBuilder.Entity<Phong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PHONG__3214EC0727242405");

            entity.ToTable("PHONG");

            entity.HasIndex(e => e.MaPhong, "UQ__PHONG__20BD5E5A48186090").IsUnique();

            entity.Property(e => e.LoaiPhong).HasMaxLength(50);
            entity.Property(e => e.MaPhong).HasMaxLength(20);
            entity.Property(e => e.TenPhong).HasMaxLength(50);
        });

        modelBuilder.Entity<Sinhvien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SINHVIEN__3214EC07105325A0");

            entity.ToTable("SINHVIEN");

            entity.HasIndex(e => e.MaSv, "UQ__SINHVIEN__2725087BB0D06AB9").IsUnique();

            entity.Property(e => e.DiaChiSv).HasMaxLength(255);
            entity.Property(e => e.EmailSv)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GtSv).HasMaxLength(10);
            entity.Property(e => e.MaSv).HasMaxLength(20);
            entity.Property(e => e.SdtSv)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenSv).HasMaxLength(100);

            entity.HasOne(d => d.Lop).WithMany(p => p.Sinhviens)
                .HasForeignKey(d => d.LopId)
                .HasConstraintName("FK__SINHVIEN__LopId__5629CD9C");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.Sinhviens)
                .HasForeignKey(d => d.TaiKhoanId)
                .HasConstraintName("FK__SINHVIEN__TaiKho__571DF1D5");
        });

        modelBuilder.Entity<Taikhoan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TAIKHOAN__3214EC07A8207E53");

            entity.ToTable("TAIKHOAN");

            entity.HasIndex(e => e.TenDangNhap, "UQ__TAIKHOAN__55F68FC0F73B3C88").IsUnique();

            entity.Property(e => e.GmailTk)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VaiTro).HasMaxLength(50);
        });

        modelBuilder.Entity<Thongbao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__THONGBAO__3214EC07BB55D966");

            entity.ToTable("THONGBAO");

            entity.Property(e => e.LoaiTb).HasMaxLength(50);
            entity.Property(e => e.ThoiGianGuiTb).HasColumnType("datetime");
            entity.Property(e => e.TieuDeTb).HasMaxLength(255);

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.Thongbaos)
                .HasForeignKey(d => d.TaiKhoanId)
                .HasConstraintName("FK__THONGBAO__TaiKho__4D94879B");
        });

        modelBuilder.Entity<Yecauhocvu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__YECAUHOC__3214EC071DE91F77");

            entity.ToTable("YECAUHOCVU");

            entity.Property(e => e.LoaiYcHv).HasMaxLength(100);
            entity.Property(e => e.NgayGuiYcHv).HasColumnType("datetime");
            entity.Property(e => e.TieuDeYcHv).HasMaxLength(255);

            entity.HasOne(d => d.SinhVien).WithMany(p => p.Yecauhocvus)
                .HasForeignKey(d => d.SinhVienId)
                .HasConstraintName("FK__YECAUHOCV__SinhV__619B8048");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
