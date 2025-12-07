using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TranVanTung_231230954.Models;
using TranVanTung_231230954.Models.Entity;

namespace TranVanTung_231230954.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            QlhangHoaContext context = new QlhangHoaContext();
            List<HangHoa> listHangHoa = context.HangHoas.Where(h => h.Gia >= 100).ToList();
            return View(listHangHoa);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult LoadProductByCategory(int maLoai)
        {
            QlhangHoaContext context = new QlhangHoaContext();
            var listHangHoa = context.HangHoas.Where(h => h.MaLoai == maLoai && h.Gia >= 100).ToList();
            return PartialView("MainContent", listHangHoa);
        }
        public IActionResult CreateProduct()
        {
            ViewBag.MaLoai = new SelectList(new QlhangHoaContext().LoaiHangs.ToList(), "MaLoai", "TenLoai");
            return View();
        }
        [HttpPost]
        public IActionResult CreateProduct(HangHoa hangHoa)
        {
            QlhangHoaContext context = new QlhangHoaContext();
            if (!ModelState.IsValid)
            {
                ViewBag.MaLoai = new SelectList(new QlhangHoaContext().LoaiHangs.ToList(), "MaLoai", "TenLoai");
                return View(hangHoa);

            }
            context.HangHoas.Add(hangHoa);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult SearchProduct(string? tuKhoa)
        {
            QlhangHoaContext context = new QlhangHoaContext();
            List<HangHoa> listHangHoa = new List<HangHoa>();
            var query = context.HangHoas.AsQueryable();
            query = query.Where(h => h.Gia >= 100);
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(h => h.TenHang.Contains(tuKhoa));
            }
            listHangHoa = query.ToList();
            return PartialView("MainContent", listHangHoa);
        }
        public IActionResult DeleteProduct(int maHang)
        {
            QlhangHoaContext context = new QlhangHoaContext();
            var hangHoa = context.HangHoas.Find(maHang);
            if (hangHoa == null)
            {
                Console.WriteLine("Không tìm th?y hàng hóa v?i mã hàng: " + maHang);
            }
            return View(hangHoa);
        }
        [HttpPost]
        public IActionResult DeleteProductConfirmed(int maHang)
        {
            QlhangHoaContext context = new QlhangHoaContext();
            var hangHoa = context.HangHoas.Find(maHang);
            if (hangHoa != null)
            {
                context.HangHoas.Remove(hangHoa);
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
