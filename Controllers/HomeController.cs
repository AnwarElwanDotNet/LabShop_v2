using LapShop;
using LapShop.BL;
using LapShop.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    public class HomeController : Controller
    {
        private readonly IItems oClsItems;
        private readonly ISettings oClsSettings;
        private readonly ISlider oClsSlider;
        private readonly ICategories OClsCategories;
        private readonly LapShopDbContext _context;
        public HomeController(LapShopDbContext context, IItems items, 
            ISettings settings, ISlider slider, ICategories oClsCategories)
        {
            _context = context;
            oClsItems = items;
            oClsSettings = settings;
            oClsSlider = slider;
            OClsCategories = oClsCategories;
        }
        // GET: HomeController
        public ActionResult Index()
        {

            var Vm = new VmHomePage();
            Vm.listAllItems = oClsItems.GetAllItemsInHomePage().Skip(20).Take(20).ToList();
            Vm.listRecommendedItems = oClsItems.GetAllItemsInHomePage().Skip(60).Take(10).ToList();
            Vm.listNewItems = oClsItems.GetAllItemsInHomePage().Skip(90).Take(10).ToList();
            Vm.listFreeDevivry = oClsItems.GetAllItemsInHomePage().Skip(200).Take(10).ToList();
            //Vm.Settings = oClsSettings.GetSettings();
            Vm.listSlider = oClsSlider.GetAllSlider();
            Vm.listCategories = OClsCategories.GetAllCategories().Take(4).ToList();
            return View(Vm);
        }

    }
}
