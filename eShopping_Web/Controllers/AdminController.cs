using eShopping_Web.Models;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eShopping_Web.Controllers
{
    public class AdminController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["Admin"] != null)
                return RedirectToAction("Index", "Admin");

            return View();
        }

        [HttpPost]
        public ActionResult Login(string TenDangNhap, string MatKhau)
        {
            if (TenDangNhap == "admin" && MatKhau == "123")
            {
                Session["Admin"] = true;
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        public ActionResult Index()
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "Dashboard";
            ViewBag.PageTitle = "Dashboard";

            ViewBag.TongSanPham = db.SanPham.Count();
            ViewBag.TongDonHang = db.DonHang.Count();
            ViewBag.TongKhachHang = db.KhachHang.Count();
            ViewBag.DoanhThu = db.DonHang.Sum(d => (decimal?)d.TongTien) ?? 0;

            return View();
        }

        public ActionResult Logout()
        {
            Session.Remove("Admin");
            return RedirectToAction("Login", "Admin");
        }

        public ActionResult SanPham()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Quản lý sản phẩm";

            var ds = db.SanPham.OrderByDescending(x => x.MaSP).ToList();
            return View(ds);
        }

        public ActionResult ThemSanPham()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Thêm sản phẩm";
            ViewBag.MaNhom = new SelectList(db.NhomSanPham, "MaNhom", "TenNhom");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSanPham(SanPham sp, HttpPostedFileBase ImageFile)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(ImageFile.FileName);
                    string folderPath = Server.MapPath("~/Images/");
                    if (!System.IO.Directory.Exists(folderPath))
                    {
                        System.IO.Directory.CreateDirectory(folderPath);
                    }
                    string path = System.IO.Path.Combine(folderPath, fileName);
                    ImageFile.SaveAs(path);
                    sp.HinhAnh = "/Images/" + fileName;
                }
                else
                {
                    sp.HinhAnh = "";
                }

                sp.MaCode = "SP" + DateTime.Now.ToString("ddMMyyHHmm");

                if (sp.MaNhom == null)
                {
                    var nhomDauTien = db.NhomSanPham.FirstOrDefault();
                    sp.MaNhom = nhomDauTien != null ? nhomDauTien.MaNhom : 1;
                }
                if (string.IsNullOrEmpty(sp.HangSX))
                {
                    sp.HangSX = "Đang cập nhật";
                }
                db.SanPham.Add(sp);
                db.SaveChanges();
                return RedirectToAction("SanPham");
            }

            ViewBag.MaNhom = new SelectList(db.NhomSanPham, "MaNhom", "TenNhom", sp.MaNhom);

            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaSanPham(SanPham sp)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                var sanPhamDB = db.SanPham.Find(sp.MaSP);

                if (sanPhamDB != null)
                {
                    sanPhamDB.TenSP = sp.TenSP;
                    sanPhamDB.DonGia = sp.DonGia;
                    sanPhamDB.SoLuongTon = sp.SoLuongTon;

                    db.SaveChanges();
                    return RedirectToAction("SanPham");
                }
            }

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Sửa sản phẩm";
            return View(sp);
        }

        public ActionResult XoaSanPham(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            var sp = db.SanPham.Find(id);
            if (sp != null)
            {
                db.SanPham.Remove(sp);
                db.SaveChanges();
            }
            return RedirectToAction("SanPham");
        }

        public ActionResult DonHang(string trangThai = "")
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "DonHang";
            ViewBag.PageTitle = "Quản lý đơn hàng";

            var ds = db.DonHang.AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
            {
                int tt = int.Parse(trangThai);
                ds = ds.Where(d => d.TrangThaiThanhToan == tt);
            }

            var list = ds.OrderByDescending(d => d.NgayDat).ToList();

            return View(list);
        }

        public ActionResult ChiTietDonHang(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "DonHang";
            ViewBag.PageTitle = "Chi tiết đơn hàng";

            var don = db.DonHang.Find(id);
            if (don == null) return HttpNotFound();

            var chiTiet = db.ChiTietDonHang
                .Where(c => c.MaDH == id)
                .ToList();

            ViewBag.ChiTiet = chiTiet;
            return View(don);
        }

        public ActionResult KhachHang()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "KhachHang";
            ViewBag.PageTitle = "Quản lý khách hàng";

            var ds = db.KhachHang
                       .OrderByDescending(k => k.MaKH)
                       .ToList();

            return View(ds);
        }

        public ActionResult ChiTietKhachHang(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "KhachHang";
            ViewBag.PageTitle = "Chi tiết khách hàng";

            var kh = db.KhachHang.Find(id);
            if (kh == null) return HttpNotFound();

            var don = db.DonHang.Where(d => d.MaKH == id).ToList();
            ViewBag.DonHang = don;
            ViewBag.TongChiTieu = don.Sum(d => (decimal?)d.TongTien) ?? 0;

            return View(kh);
        }
    }
}
