using Microsoft.AspNetCore.Mvc;
using TranVanTung_231230954.Models.Entity;

namespace TranVanTung_231230954.ViewComponents
{
    public class MainViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            QlhangHoaContext context = new QlhangHoaContext();
            var products = context.HangHoas.Where(h =>h.Gia >= 100).ToList();
            return View("MainContent", products);
        }
    }
}
