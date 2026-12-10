using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DataAccess.Entities;

namespace QuanLySinhVien.DataAccess;

public partial class QuanLySinhVienDbContext : DbContext
{
    public QuanLySinhVienDbContext(DbContextOptions<QuanLySinhVienDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DangKyHocPhan> DangKyHocPhans { get; set; }

    public virtual DbSet<Diem> Diems { get; set; }

    public virtual DbSet<Khoa> Khoas { get; set; }

    public virtual DbSet<Lop> Lops { get; set; }

    public virtual DbSet<LopHocPhan> LopHocPhans { get; set; }

    public virtual DbSet<MonHoc> MonHocs { get; set; }

    public virtual DbSet<SinhVien> SinhViens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DangKyHocPhan>(entity =>
        {
            entity.HasKey(e => e.MaDk);

            entity.ToTable("DangKyHocPhan", tb => tb.HasTrigger("TR_DangKy_CapNhatSiSo"));

            entity.HasIndex(e => e.MaLhp, "IX_DK_MaLHP");

            entity.HasIndex(e => e.MaSv, "IX_DK_MaSV");

            entity.HasIndex(e => new { e.MaDk, e.TrangThai }, "UQ_DK_MaDK_TrangThai").IsUnique();

            entity.HasIndex(e => new { e.MaSv, e.MaLhp }, "UX_DK_SV_LHP_ConHieuLuc")
                .IsUnique()
                .HasFilter("([TrangThai]=N'Đã đăng ký')");

            entity.Property(e => e.MaDk).HasColumnName("MaDK");
            entity.Property(e => e.MaLhp)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MaLHP");
            entity.Property(e => e.MaSv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaSV");
            entity.Property(e => e.NgayDangKy)
                .HasDefaultValueSql("(getdate())", "DF_DK_NgayDangKy")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayHuy).HasColumnType("datetime");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .HasDefaultValue("Đã đăng ký", "DF_DK_TrangThai");

            entity.HasOne(d => d.MaLhpNavigation).WithMany(p => p.DangKyHocPhans)
                .HasForeignKey(d => d.MaLhp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DK_LHP");

            entity.HasOne(d => d.MaSvNavigation).WithMany(p => p.DangKyHocPhans)
                .HasForeignKey(d => d.MaSv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DK_SinhVien");
        });

        modelBuilder.Entity<Diem>(entity =>
        {
            entity.HasKey(e => e.MaDk);

            entity.ToTable("Diem");

            entity.Property(e => e.MaDk)
                .ValueGeneratedNever()
                .HasColumnName("MaDK");
            entity.Property(e => e.Diem4).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.DiemChu)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.DiemQuaTrinh).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.DiemThi).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.DiemTongKet).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.TrangThaiDk)
                .HasMaxLength(20)
                .HasDefaultValue("Đã đăng ký", "DF_Diem_TrangThaiDK")
                .HasColumnName("TrangThaiDK");

            entity.HasOne(d => d.DangKyHocPhan).WithMany(p => p.Diems)
                .HasPrincipalKey(p => new { p.MaDk, p.TrangThai })
                .HasForeignKey(d => new { d.MaDk, d.TrangThaiDk })
                .HasConstraintName("FK_Diem_DK");
        });

        modelBuilder.Entity<Khoa>(entity =>
        {
            entity.HasKey(e => e.MaKhoa);

            entity.ToTable("Khoa");

            entity.HasIndex(e => e.TenKhoa, "UQ_Khoa_TenKhoa").IsUnique();

            entity.Property(e => e.MaKhoa)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenKhoa).HasMaxLength(100);
        });

        modelBuilder.Entity<Lop>(entity =>
        {
            entity.HasKey(e => e.MaLop);

            entity.ToTable("Lop");

            entity.HasIndex(e => new { e.MaKhoa, e.TenLop }, "UQ_Lop_Khoa_TenLop").IsUnique();

            entity.Property(e => e.MaLop)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MaKhoa)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenLop).HasMaxLength(100);

            entity.HasOne(d => d.MaKhoaNavigation).WithMany(p => p.Lops)
                .HasForeignKey(d => d.MaKhoa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lop_Khoa");
        });

        modelBuilder.Entity<LopHocPhan>(entity =>
        {
            entity.HasKey(e => e.MaLhp);

            entity.ToTable("LopHocPhan");

            entity.HasIndex(e => e.MaMon, "IX_LHP_MaMon");

            entity.Property(e => e.MaLhp)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("MaLHP");
            entity.Property(e => e.GiangVien).HasMaxLength(100);
            entity.Property(e => e.MaMon)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.NamHoc)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.SiSoHienTai).ValueGeneratedOnAddOrUpdate();

            entity.HasOne(d => d.MaMonNavigation).WithMany(p => p.LopHocPhans)
                .HasForeignKey(d => d.MaMon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LHP_MonHoc");
        });

        modelBuilder.Entity<MonHoc>(entity =>
        {
            entity.HasKey(e => e.MaMon);

            entity.ToTable("MonHoc");

            entity.HasIndex(e => e.TenMon, "UQ_MonHoc_TenMon").IsUnique();

            entity.Property(e => e.MaMon)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TenMon).HasMaxLength(100);
        });

        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.HasKey(e => e.MaSv);

            entity.ToTable("SinhVien");

            entity.HasIndex(e => e.HoTen, "IX_SinhVien_HoTen");

            entity.HasIndex(e => e.MaLop, "IX_SinhVien_MaLop");

            entity.HasIndex(e => e.Email, "UQ_SinhVien_Email").IsUnique();

            entity.Property(e => e.MaSv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("MaSV");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasMaxLength(3);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaLop)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.MaLopNavigation).WithMany(p => p.SinhViens)
                .HasForeignKey(d => d.MaLop)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SinhVien_Lop");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
