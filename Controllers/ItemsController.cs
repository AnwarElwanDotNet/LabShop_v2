using LapShop;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    public class ItemsController : Controller
    {
        // GET: ItemsController
        private readonly IItems _ClsItems;
        private readonly IItemImages _ClsItemImages;
        public ItemsController(IItems items,IItemImages itemImages)
        {
            _ClsItems = items;
            _ClsItemImages = itemImages;
        }
        public ActionResult ItemDetails(int id)
        {
            VmItemDetails vmItemDetails = new VmItemDetails();
            vmItemDetails.ItemDetails = _ClsItems.GetItemById(id);
            vmItemDetails.listItemImage = _ClsItemImages.GetImagesByItemId(id);
            vmItemDetails.listRecommendedItems = _ClsItems.GetRecommendedItems(id).Take(20).ToList();
            return View(vmItemDetails);
        }

        public ActionResult ItemList()
        {
            return View(); 
        }


    }
}
