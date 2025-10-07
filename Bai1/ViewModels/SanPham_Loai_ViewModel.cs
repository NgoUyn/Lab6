using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Bai1.Models;

namespace Bai1.ViewModels
{
    public class SanPham_Loai_ViewModel
    {
        public List<SanPham> sanPhams { get; set; }
        public List<Loai> loais { get; set; }
        public List<HoaDon> hoaDons { get; set; }
    }
}