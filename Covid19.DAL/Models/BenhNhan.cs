using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Covid19.DAL.Models;

public class BenhNhan
{
    public string MaBN { get; set; } = string.Empty;
    public string TenBN { get; set; } = string.Empty;

    public int MaTT { get; set; }
    public string? GhiChu { get; set; }

    // Mã bệnh nhân lây nhiễm trực tiếp; null nếu không có nguồn lây
    public string? BNTXG { get; set; }

    public TinhTrang TinhTrang { get; set; } = null!;
}
