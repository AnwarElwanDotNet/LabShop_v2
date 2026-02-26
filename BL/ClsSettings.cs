using LapShop.Entities;

namespace LapShop;

public class ClsSettings : ISettings
{
    private readonly LapShopDbContext _Context;

    public ClsSettings(LapShopDbContext context)
    {
        _Context = context;
    }

    public TbSettings GetAllSeting()
    {
        try
        {
            var settings = _Context.TbSettings.FirstOrDefault();
            return settings;
        }
        catch 
        {            return new TbSettings();
        }

    }

    public bool Save(TbSettings settings)
    {
        try
        {
            _Context.TbSettings.Add(settings);
            _Context.SaveChanges();
            return true;
        }
        catch 
        {
            {
                return false;
            }
        }
    }
}
