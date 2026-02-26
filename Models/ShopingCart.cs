namespace LapShop;

public class ShopingCart
{
    public ShopingCart()
    {
        listItems = new List<ShopingCartItem>();
    }
    public List<ShopingCartItem> listItems { get; set; }
    public decimal Total { get; set; }
    public string PromoCode { get; set; }
}
