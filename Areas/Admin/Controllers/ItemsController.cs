using Microsoft.AspNetCore.Mvc.Rendering;
using LapShop;
using LapShop.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace LapShop.Areas.Admin.Controllers
{
    //[Authorize(Roles = "Admin,Data Entry")]
    [Area("Admin")]
    public class ItemsController : Controller
    {
        private readonly IItems _ClsItems;
        private readonly ICategories _ClsCategories;
        private readonly IItemsType _ClsItemsType;
        private readonly IOS _ClsOs;
        // GET: ItemsController
        public ItemsController(LapShopDbContext context, IItems items, ICategories categories,
        IItemsType itemsType, IOS oS)
        {
            _ClsItems = items;
            _ClsCategories = categories;
            _ClsItemsType = itemsType;
            _ClsOs = oS;
        }
        public ActionResult List()
        {
            ViewBag.listCategories =
             new SelectList(_ClsCategories.GetAllCategoriesSimple(), "CategoryId", "CategoryName");
            return View(_ClsItems.GetAllItems(null));
        }
        [HttpGet]
        public ActionResult Search(int id)
        {
            ViewBag.listCategories =
              new SelectList(_ClsCategories.GetAllCategoriesSimple(), "CategoryId", "CategoryName");
            return View("List", _ClsItems.GetAllItems(id));
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Edit(int? id)
        {
            var item = new TbItem();
            if (id != null)
            {
                item = _ClsItems.EditById(id);
            }
            ViewBag.listCategories =
             new SelectList(_ClsCategories.GetAllCategoriesSimple(), "CategoryId", "CategoryName");
            ViewBag.listItemType =
             new SelectList(_ClsItemsType.GetItemTypeAll(), "ItemTypeId", "ItemTypeName");
            ViewBag.listOs =
             new SelectList(_ClsOs.GetOsAll(), "OsId", "OsName");
            return View(item);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(VwItem items, List<IFormFile> Files)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.listCategories =
           new SelectList(_ClsCategories.GetAllCategoriesSimple(), "CategoryId", "CategoryName");
                ViewBag.listItemType =
                 new SelectList(_ClsItemsType.GetItemTypeAll(), "ItemTypeId", "ItemTypeName");
                ViewBag.listOs =
                 new SelectList(_ClsOs.GetOsAll(), "OsId", "OsName");
                return View("Edit", items);
            }

            _ClsItems.SaveItems(items, Files);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            _ClsItems.Delete(id);
            return RedirectToAction("List");
        }


    }
}
