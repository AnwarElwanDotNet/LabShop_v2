using LapShop.Entities;

namespace LapShop;

public class ClsItemImage : IItemImages
{
    private readonly LapShopDbContext _Context;
    public ClsItemImage(LapShopDbContext context)
    {
        _Context = context;
    }
    public List<TbItemImage> GetImagesByItemId(int id)
    {
        try

        {
            var itemImage = _Context.TbItemImages.Where(a => a.ItemId == id).ToList();
            return itemImage;
        }
        catch
        {
            return new List<TbItemImage>();
        }
    }
}
