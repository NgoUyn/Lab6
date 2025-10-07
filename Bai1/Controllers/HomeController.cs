using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Bai1.Models;
using Bai1.ViewModels;

namespace Bai1.Controllers
{
    public class HomeController : Controller
    {
        DuLieu csdl = new DuLieu();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string phone, string password)
        {
            KhachHang khachHang = new KhachHang();
            khachHang = csdl.Login(phone, password);
            if (khachHang.MaKhachHang != 0)
            {
                Session["KhachHang"] = khachHang; // Thêm session để lưu thông tin khách hàng đăng nhập
                return Redirect("/Home/HienThiDanhSachSanPham?maLoai=-1");
            }
            else
            {
                ViewBag.Message = "FAILURE";
                return View();
            }
        
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(string tenKhachHang, string phone, string password)
        {
            // Giả sử view Register có form post các fields này
            bool success = csdl.Register(tenKhachHang, phone, password);
            if (success)
            {
                return RedirectToAction("Login"); // Đăng ký thành công, redirect về login
            }
            else
            {
                ViewBag.Message = "Đăng ký thất bại. Số điện thoại đã tồn tại.";
                return View();
            }
        }
        [HttpGet]
        public ActionResult HienThiDanhSachSanPham(int maLoai)
        {
            SanPham_Loai_ViewModel sanPham_Loai_ViewModel = new SanPham_Loai_ViewModel();
            //List<SanPham> sanpham = maLoai != -1 ? csdl.LoadSanPhamTheoMaLoai(maLoai) : csdl.dsSP;
            List<SanPham> sanpham = maLoai != -1 ? csdl.LocDanhSachSanPhamTheoLoai_WithProcedure(maLoai) : csdl.dsSP;
            //List<Loai> loai = csdl.dsLoai;
            List<Loai> loai = csdl.ThietLap_LoaiSanPham_WithProcedure();
            sanPham_Loai_ViewModel.sanPhams = sanpham;
            sanPham_Loai_ViewModel.loais = loai;
            return View(sanPham_Loai_ViewModel);
        }

        [HttpGet]
        public ActionResult ChiTietSachSanPham(int maSanPham)
        {
            SanPham sanpham = csdl.ChiTietSanPham(maSanPham);
            return View(sanpham);
        }

        public ActionResult LichSuGiaoDich()
        {

            if (Session["KhachHang"] == null)
                return RedirectToAction("Login");
            var kh = (KhachHang)Session["KhachHang"];
            DuLieu dl = new DuLieu();
            var lichSu = dl.LayLichSuGiaoDich(kh.MaKhachHang);
            SanPham_Loai_ViewModel vm = new SanPham_Loai_ViewModel();
            vm.hoaDons = lichSu; // Sử dụng view model phù hợp với view
            return View(vm);
        }
    }
}
    
