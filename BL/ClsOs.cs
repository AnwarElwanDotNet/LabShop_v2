using LapShop.Entities;

namespace LapShop;

public class ClsOs : IOS
{
    private readonly LapShopDbContext _context;
    public ClsOs(LapShopDbContext context)
    {
        _context = context;
    }
    public List<TbO> GetOsAll()
    {
        try
        {
            var Os = _context.TbOs.Where(a=>a.CurrentState == 1).ToList();
            return Os;
        }
        catch
        {
            return new List<TbO>();
        }
    }
}
