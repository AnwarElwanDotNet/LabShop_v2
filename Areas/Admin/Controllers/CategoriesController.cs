using LapShop;
using LapShop.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LapShop.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        private readonly ICategories _ClsCategories;
        private readonly LapShopDbContext _context;
        public CategoriesController(LapShopDbContext context, ICategories categories)
        {
            _context = context;
            _ClsCategories = categories;
        }


        // GET: CategoriesController
        public ActionResult List()
        {
            return View(_ClsCategories.GetAllCategories());
        }

        public ActionResult Edit(int? id)
        {
            var Categories = new TbCategory();
            if (id != null)
            {
                Categories = _ClsCategories.EditById(id);
            }
            return View(Categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Save(CategoryVM category, List<IFormFile> Files)
        {

            if (!ModelState.IsValid)
            {
                return View("Edit", category);
            }
            await _ClsCategories.Save(category, Files);

            return RedirectToAction("List");
        }




        public ActionResult Delete(int? id)
        {
            var result = _ClsCategories.Delete(id);
            if (!result)
            {
                TempData["Error"] = "Cannot delete category. It may have linked items.";
            }
            return RedirectToAction("List");
        }

    }
}
