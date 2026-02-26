using LapShop.Entities;

namespace LapShop;

public class VmItemDetails
{
    public VmItemDetails()
    {
        ItemDetails = new VwItem();
        listItemImage = new List<TbItemImage>();
        listRecommendedItems = new List<VwItem>();
    }
    public VwItem ItemDetails;
    public List<TbItemImage> listItemImage;
    public List<VwItem> listRecommendedItems;
}
