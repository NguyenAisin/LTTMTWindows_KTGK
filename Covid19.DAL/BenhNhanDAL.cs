using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL;

public class BenhNhanDAL
{
    public List<BenhNhan> GetAll()
    {
        using var db = new Covid19Context();

        return db.BenhNhans
            .Include(x => x.TinhTrang)
            .AsNoTracking()
            .ToList();
    }

    public void SaveOrUpdate(BenhNhan data)
    {
        using var db = new Covid19Context();

        var existing = db.BenhNhans.Find(data.MaBN);

        if (existing == null)
        {
            db.BenhNhans.Add(data);
        }
        else
        {
            existing.TenBN = data.TenBN;
            existing.MaTT = data.MaTT;
            existing.GhiChu = data.GhiChu;
            existing.BNTXG = data.BNTXG;
        }

        db.SaveChanges();
    }
}
