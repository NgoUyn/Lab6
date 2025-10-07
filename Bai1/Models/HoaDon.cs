using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bai1.Models
{
    public class HoaDon
    {
        public int MaHoaDon {  get; set; }
        public DateTime NgayTao { get; set; }
        public int MaKH {  get; set; }
        public List<ChiTiet> ChiTietHoaDon { get; set; } = new List<ChiTiet>();
    }
}