using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class TaiKhoanController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        // ====== Hàm mã hóa mật khẩu (Giữ nguyên) ======
        private string Hash(string input)
        {
            if (string.IsNullOrEmpty(input)) return ""; // Tránh lỗi null
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return string.Concat(bytes.Select(b => b.ToString("x2")));
            }
        }

        // ===============================
        //        ĐĂNG KÝ
        // ===============================
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(DangKyVM model, string NhapLaiMatKhau)
        {
            // 1. Kiểm tra tính hợp lệ của dữ liệu (Dựa trên các tag [Required] trong DangKyVM)
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 2. Kiểm tra mật khẩu nhập lại (Vì trong DangKyVM của bạn chưa có field này)
            if (model.MatKhau != NhapLaiMatKhau)
            {
                ModelState.AddModelError("", "Mật khẩu xác nhận không khớp!");
                return View(model);
            }

            // 3. Kiểm tra tên đăng nhập đã tồn tại chưa
            // Lưu ý: db.KhachHang là bảng trong Database, model là dữ liệu từ form
            var checkUser = db.KhachHang.FirstOrDefault(s => s.TenDangNhap == model.TenDangNhap);
            if (checkUser != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại!");
                return View(model);
            }

            // =========================================================
            // 4. QUAN TRỌNG NHẤT: CHUYỂN ĐỔI (MAPPING)
            // Từ DangKyVM (Form) ---> KhachHang (Database)
            // =========================================================
            try
            {
                KhachHang kh = new KhachHang(); // Tạo mới đối tượng Entity để lưu

                // Copy dữ liệu từ model sang kh
                kh.HoTen = model.HoTen;
                kh.NgaySinh = model.NgaySinh;
                kh.CMND = model.CMND;
                kh.DiaChi = model.DiaChi;
                kh.DienThoai = model.DienThoai;
                kh.Email = model.Email;
                kh.TenDangNhap = model.TenDangNhap;

                // Xử lý riêng cho mật khẩu: Hash trước khi lưu
                kh.MatKhauHash = Hash(model.MatKhau);

                // Các trường hệ thống tự sinh
                kh.NgayTao = DateTime.Now;

                // 5. Lưu xuống Database
                db.KhachHang.Add(kh);
                db.SaveChanges();

                // 6. Tự động đăng nhập luôn sau khi đăng ký thành công
                Session["MaKH"] = kh.MaKH;
                Session["TenKH"] = kh.HoTen;

                return RedirectToAction("Index", "TrangChu"); // Chuyển về trang chủ
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                // Bắt lỗi validation của Entity Framework để biết sai ở đâu
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        ModelState.AddModelError("", $"Lỗi DB: {validationError.ErrorMessage}");
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi hệ thống: {ex.Message}");
                return View(model);
            }
        }
        // ===============================
        //        ĐĂNG NHẬP (ĐÃ SỬA)
        // ===============================
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string TenDangNhap, string MatKhau)
        {
            // 1. Kiểm tra dữ liệu trống
            if (string.IsNullOrEmpty(TenDangNhap) || string.IsNullOrEmpty(MatKhau))
            {
                ModelState.AddModelError("", "Vui lòng nhập tên đăng nhập và mật khẩu");
                return View();
            }

            // 2. Mã hóa mật khẩu người dùng nhập vào để so sánh
            string passHash = Hash(MatKhau);

            // 3. Tìm trong DB (Dùng SingleOrDefault hoặc FirstOrDefault)
            var kh = db.KhachHang.FirstOrDefault(s => s.TenDangNhap == TenDangNhap.Trim() && s.MatKhauHash == passHash);

            if (kh != null)
            {
                // Đăng nhập thành công -> Lưu Session
                Session["MaKH"] = kh.MaKH;
                Session["TenKH"] = kh.HoTen;

                // Chuyển hướng về trang chủ
                return RedirectToAction("Index", "TrangChu"); // Kiểm tra lại tên Controller Home hay TrangChu nhé
            }
            else
            {
                // Đăng nhập thất bại
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng!");
                return View();
            }
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("DangNhap");
        }
    }
}