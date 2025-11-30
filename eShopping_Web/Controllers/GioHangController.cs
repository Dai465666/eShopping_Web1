using eShopping_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace eShopping_Web.Controllers
{
    public class GioHangController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        // 1. Lấy giỏ hàng từ Session
        private List<CartItem> LayGioHang()
        {
            var cart = Session["GIOHANG"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["GIOHANG"] = cart;
            }
            return cart;
        }

        // 2. Trang xem giỏ hàng
        public ActionResult Index()
        {
            var cart = LayGioHang();
            return View(cart);
        }

        // =============================================================
        // 3. HÀM AJAX: Thêm vào giỏ
        // =============================================================
        [HttpPost]
        public JsonResult ThemVaoGio(int maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null)
            {
                return Json(new { status = false, message = "Sản phẩm không tồn tại" });
            }

            // [MỚI] Kiểm tra nếu hết hàng ngay từ đầu
            if (sp.SoLuongTon <= 0)
            {
                return Json(new { status = false, message = "Sản phẩm này đã hết hàng!" });
            }

            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.DonGia,
                    SoLuong = 1,
                    HinhAnh = sp.HinhAnh
                });
            }
            else
            {
                // [MỚI] Kiểm tra trước khi tăng số lượng
                if (item.SoLuong + 1 > sp.SoLuongTon)
                {
                    return Json(new { status = false, message = "Kho chỉ còn " + sp.SoLuongTon + " sản phẩm!" });
                }
                item.SoLuong++;
            }

            Session["GIOHANG"] = cart;

            return Json(new
            {
                status = true,
                message = "Đã thêm sản phẩm vào giỏ hàng thành công!",
                totalQty = cart.Sum(x => x.SoLuong)
            });
        }

        // =============================================================
        // 4. Hàm Thêm cũ (Fallback)
        // =============================================================
        public ActionResult Them(int maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null) return HttpNotFound();

            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.DonGia,
                    SoLuong = 1,
                    HinhAnh = sp.HinhAnh
                });
            }
            else
            {
                // Logic kiểm tra tồn ở đây nếu cần (tương tự hàm trên)
                item.SoLuong++;
            }

            Session["GIOHANG"] = cart;
            return RedirectToAction("Index");
        }

        // 5. Xóa sản phẩm
        public ActionResult Xoa(int maSP)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item != null)
            {
                cart.Remove(item);
                Session["GIOHANG"] = cart;
            }

            return RedirectToAction("Index");
        }

        // =============================================================
        // [QUAN TRỌNG] 6. Cập nhật số lượng có check Tồn Kho
        // =============================================================
        [HttpPost]
        public JsonResult CapNhatSoLuongItem(int maSP, int soLuong)
        {
            var cart = Session["GIOHANG"] as List<CartItem>;
            if (cart == null) return Json(new { status = false });

            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            if (item == null) return Json(new { status = false });

            // 1. Tìm sản phẩm trong DB để lấy Tồn kho thực tế
            var sanPhamDB = db.SanPham.Find(maSP);

            // 2. Kiểm tra tồn kho
            if (sanPhamDB != null)
            {
                if (soLuong > sanPhamDB.SoLuongTon)
                {
                    // Trả về False và thông báo lỗi + Số lượng tối đa để JS reset lại ô input
                    return Json(new
                    {
                        status = false,
                        message = "Xin lỗi, kho chỉ còn " + sanPhamDB.SoLuongTon + " sản phẩm.",
                        maxStock = sanPhamDB.SoLuongTon
                    });
                }
            }

            // 3. Nếu đủ hàng -> Cập nhật
            item.SoLuong = soLuong < 1 ? 1 : soLuong;
            Session["GIOHANG"] = cart;

            // 4. Trả về kết quả thành công
            return Json(new
            {
                status = true,
                thanhTien = item.ThanhTien.ToString("N0") + " đ",
                tongTien = cart.Sum(x => x.ThanhTien).ToString("N0") + " đ"
            });
        }
    }
}