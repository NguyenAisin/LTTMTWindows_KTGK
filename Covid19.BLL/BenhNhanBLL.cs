using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL;

public class BenhNhanBLL
{
    private readonly BenhNhanDAL benhNhanDAL = new();
    private readonly TinhTrangDAL tinhTrangDAL = new();

    public List<BenhNhanView> GetAll()
    {
        var danhSach = benhNhanDAL.GetAll()
            .OrderBy(x => x.MaBN)
            .ToList();

        var theoMa = danhSach.ToDictionary(x => x.MaBN);

        return danhSach.Select(x => new BenhNhanView
        {
            MaBN = x.MaBN,
            TenBN = x.TenBN,
            MaTT = x.MaTT,
            GhiChu = x.GhiChu,
            BNTXG = x.BNTXG,
            TinhTrang = x.TinhTrang.TenTT,
            F = TinhF(x, theoMa, new HashSet<string>())
        }).ToList();
    }

    private static string TinhF(
        BenhNhan bn,
        Dictionary<string, BenhNhan> theoMa,
        HashSet<string> dangTinh)
    {
        if (string.IsNullOrWhiteSpace(bn.BNTXG))
            return "F0";

        if (!dangTinh.Add(bn.MaBN))
            return "";

        if (!theoMa.TryGetValue(bn.BNTXG, out var nguonLay))
            return "";

        string fNguon = TinhF(nguonLay, theoMa, dangTinh);
        dangTinh.Remove(bn.MaBN);

        if (string.IsNullOrEmpty(fNguon) ||
            !int.TryParse(fNguon.Substring(1), out int cap))
            return "";

        return $"F{cap + 1}";
    }

    public List<TinhTrangView> GetTinhTrangAll()
    {
        return tinhTrangDAL.GetAll()
            .Select(x => new TinhTrangView
            {
                MaTT = x.MaTT,
                TenTT = x.TenTT
            })
            .ToList();
    }

    public List<NguonLayView> GetNguonLayAll()
    {
        var result = benhNhanDAL.GetAll()
            .OrderBy(x => x.MaBN)
            .Select(x => new NguonLayView
            {
                MaBN = x.MaBN,
                TenHienThi = x.MaBN + " - " + x.TenBN
            })
            .ToList();

        result.Insert(0, new NguonLayView
        {
            MaBN = null,
            TenHienThi = ""
        });

        return result;
    }

    public KetQuaCapNhat CapNhat(
        string maBN,
        string tenBN,
        int maTT,
        string? ghiChu,
        string? bntxg)
    {
        maBN = maBN.Trim();
        tenBN = tenBN.Trim();

        if (string.IsNullOrWhiteSpace(maBN) ||
            string.IsNullOrWhiteSpace(tenBN))
            return KetQuaCapNhat.ThieuThongTin;

        if (maBN.Length != 6)
            return KetQuaCapNhat.SaiMaBN;

        benhNhanDAL.SaveOrUpdate(new BenhNhan
        {
            MaBN = maBN,
            TenBN = tenBN,
            MaTT = maTT,
            GhiChu = ghiChu,
            BNTXG = string.IsNullOrWhiteSpace(bntxg) ? null : bntxg
        });

        return KetQuaCapNhat.ThanhCong;
    }
}

public enum KetQuaCapNhat
{
    ThanhCong,
    ThieuThongTin,
    SaiMaBN
}

public class BenhNhanView
{
    public string MaBN { get; set; } = "";
    public string TenBN { get; set; } = "";
    public int MaTT { get; set; }
    public string? GhiChu { get; set; }
    public string? BNTXG { get; set; }
    public string TinhTrang { get; set; } = "";
    public string F { get; set; } = "";
}

public class TinhTrangView
{
    public int MaTT { get; set; }
    public string TenTT { get; set; } = "";
}

public class NguonLayView
{
    public string? MaBN { get; set; }
    public string TenHienThi { get; set; } = "";
}