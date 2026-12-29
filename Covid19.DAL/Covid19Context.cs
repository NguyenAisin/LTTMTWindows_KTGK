using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL;

public class Covid19Context : DbContext
{
    public DbSet<TinhTrang> TinhTrangs { get; set; } = null!;
    public DbSet<BenhNhan> BenhNhans { get; set; } = null!;

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=Covid19;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
            );
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TinhTrang>(entity =>
        {
            entity.ToTable("TinhTrang");
            entity.HasKey(x => x.MaTT);

            entity.Property(x => x.MaTT)
                .ValueGeneratedNever();

            entity.Property(x => x.TenTT)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasMany(x => x.BenhNhans)
                .WithOne(x => x.TinhTrang)
                .HasForeignKey(x => x.MaTT)
                .IsRequired();

            entity.HasData(
                new TinhTrang { MaTT = 1, TenTT = "Âm Tính" },
                new TinhTrang { MaTT = 2, TenTT = "Dương Tính" },
                new TinhTrang { MaTT = 3, TenTT = "Tái Nhiễm" }
            );
        });

        modelBuilder.Entity<BenhNhan>(entity =>
        {
            entity.ToTable("BenhNhan");
            entity.HasKey(x => x.MaBN);

            entity.Property(x => x.MaBN)
                .HasMaxLength(6)
                .IsRequired();

            entity.Property(x => x.TenBN)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.GhiChu)
                .IsRequired(false);

            entity.Property(x => x.BNTXG)
                .HasMaxLength(6)
                .IsRequired(false);

            entity.HasData(
                new BenhNhan
                {
                    MaBN = "BN1342",
                    TenBN = "Nguyễn Văn A",
                    MaTT = 2,
                    GhiChu = "Sau khi trở về từ khu cách ly tập trung để cách ly tại nhà, bệnh nhân 1342 không tuân thủ quy định.",
                    BNTXG = null
                },
                new BenhNhan
                {
                    MaBN = "BN1347",
                    TenBN = "Nguyễn Văn B",
                    MaTT = 2,
                    GhiChu = "Nhập cảnh trên chuyến bay VN5301 từ Nhật – Cần Thơ – Sài Gòn; cách ly tại khu cách ly của hãng hàng không Vietnam Airlines.",
                    BNTXG = "BN1342"
                },
                new BenhNhan
                {
                    MaBN = "BN1515",
                    TenBN = "Nguyễn Văn C",
                    MaTT = 2,
                    GhiChu = "Từ Qatar nhập cảnh Sân bay Tân Sơn Nhất trên chuyến bay QR970 ngày 9/1/2021; cách ly ngay sau khi nhập cảnh tại TP. Hồ Chí Minh.",
                    BNTXG = null
                },
                new BenhNhan
                {
                    MaBN = "BN2222",
                    TenBN = "Nguyễn Văn D",
                    MaTT = 3,
                    GhiChu = "Tiếp xúc gần với bệnh nhân 1347.",
                    BNTXG = "BN1347"
                }
            );
        });
    }
}