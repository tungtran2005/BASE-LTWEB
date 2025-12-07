using Microsoft.AspNetCore.Mvc;
using TranVanTung_231230954.Models.Entity;

namespace TranVanTung_231230954.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            QlhangHoaContext _context = new QlhangHoaContext();
            var loaiHangs = _context.LoaiHangs.ToList();
            return View("TopNav", loaiHangs);
        }

    }
}
