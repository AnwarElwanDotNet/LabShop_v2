using Newtonsoft.Json;
using LapShop;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using LapShop.Entities;
using Microsoft.AspNetCore.Identity;
namespace MyApp.Namespace
{
    public class OrderController : Controller
    {
        private IItems _ClsItems;
        private ISalesInvoice _ClsSalesInvoice;
        UserManager<ApplicationUser> _UserManager;
        public OrderController(IItems items,UserManager<ApplicationUser> userManager,
        ISalesInvoice salesInvoice)
        {
            _ClsItems = items;
            _UserManager = userManager;
            _ClsSalesInvoice = salesInvoice;
        }
        // GET: OrderController
        public ActionResult Cart()
        {

            var CookiesData = HttpContext.Request.Cookies["Cart"];
            ShopingCart Cart = string.IsNullOrEmpty(CookiesData)
            ? new ShopingCart()
           : JsonConvert.DeserializeObject<ShopingCart>(CookiesData);


            return View(Cart);
        }
        public ActionResult MyOrders()
        {
            return View();
        }
        [Authorize]
        public async Task<ActionResult> OrderSuccess()
        {
            ShopingCart shopingCart = new ShopingCart();
            if (HttpContext.Session.GetString("Cart") != null)

                shopingCart = JsonConvert.DeserializeObject<ShopingCart>(HttpContext.Session.GetString("Cart"));
            await SaveOrder(shopingCart);

            return View(shopingCart);
        }

        public async Task SaveOrder(ShopingCart shopingCart)
        {
            try
            {
                List<TbSalesInvoiceItem> tbSalesInvoiceItems = new List<TbSalesInvoiceItem>();
                foreach(var item in shopingCart.listItems)
                {
                   tbSalesInvoiceItems.Add(new TbSalesInvoiceItem()
                   {
                       ItemId = item.ItemId,
                       Qty = item.Qty,
                       InvoicePrice = item.Price
                   });
                }

                var user = await _UserManager.GetUserAsync(User);
                TbSalesInvoice tbSalesInvoice = new TbSalesInvoice()
                {
                    InvoiceDate = DateTime.Now,
                    CustomerId = Guid.Parse(user.Id),
                    DelivryDate = DateTime.Now.AddDays(5),
                    CreatedBy = user.Id,
                    CreatedDate = DateTime.Now
                };

                _ClsSalesInvoice.Save(tbSalesInvoice,tbSalesInvoiceItems,true);
            }
            catch(Exception ex)
            {
              
            }
        }

        public ActionResult AddToCart(int itemId)
        {

            ShopingCart Cart = HttpContext.Request.Cookies["Cart"] != null ?
            JsonConvert.DeserializeObject<ShopingCart>(HttpContext.Request.Cookies["Cart"])
            : new ShopingCart();

            var item = _ClsItems.EditById(itemId);
            if (item == null)
            {
                return NotFound();
            }

            var itemInList = Cart.listItems.FirstOrDefault(a => a.ItemId == itemId);
            if (itemInList != null)
            {
                itemInList.Qty++;
                itemInList.Total = itemInList.Qty * itemInList.Price;
            }
            else
            {
                Cart.listItems.Add(new ShopingCartItem
                {
                    ItemId = item.ItemId,
                    ItemName = item.ItemName,
                    ImageName = item.ImageName,
                    Price = item.SalesPrice,
                    Qty = 1,
                    Total = item.SalesPrice
                });
            }
            Cart.Total = Cart.listItems.Sum(a => a.Total);
            HttpContext.Response.Cookies.Append("Cart", JsonConvert.SerializeObject(Cart));
            return RedirectToAction("Cart");
        }
    }
}
