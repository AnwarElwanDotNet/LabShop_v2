using LapShop.BL;
using Microsoft.AspNetCore.Mvc;

namespace LapShop.Controllers
{
    public class PagesController : Controller
    {
        IPages OClsPages;
        public PagesController(IPages pages)
        {
            OClsPages = pages;
        }
        public IActionResult List(int id)
        {
            return View(OClsPages.GetById(id));
        }
    }
}
