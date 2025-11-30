using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class SanPhamController : Controller
    {
        // Khởi tạo DbContext sinh từ EDMX
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        // HIỂN THỊ DANH SÁCH SẢN PHẨM
   
        public ActionResult DanhSach(int? maNhom)
        {
            var data = db.SanPham.AsQueryable();

            if (maNhom.HasValue)
                data = data.Where(sp => sp.MaNhom == maNhom.Value);

            return View(data.ToList());
        }

   
        // HIỂN THỊ CHI TIẾT SẢN PHẨM
      
        public ActionResult ChiTiet(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp == null) return HttpNotFound();

            return View(sp);
        }
    }
}
