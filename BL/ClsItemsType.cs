using LapShop.Entities;

namespace LapShop;



public class ClsItemsType : IItemsType
{
    private readonly LapShopDbContext _context;
    public ClsItemsType(LapShopDbContext context)
    {
        _context = context;
    }
    public List<TbItemType> GetItemTypeAll()
    {
        try
        {
            var ItemType = _context.TbItemTypes.Where(a=>a.CurrentState == 1).ToList();
            return ItemType;
        }
        catch
        {
            return new List<TbItemType>();
        }
    }
}
