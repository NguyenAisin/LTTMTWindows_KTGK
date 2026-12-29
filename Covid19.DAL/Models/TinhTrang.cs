using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Covid19.DAL.Models;
public class TinhTrang
{
    public int MaTT { get; set; }
    public string TenTT { get; set; } = string.Empty;

    // Một tình trạng có nhiều bệnh nhân
    public ICollection<BenhNhan> BenhNhans { get; set; } = new List<BenhNhan>();
}