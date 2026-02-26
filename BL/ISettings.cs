namespace LapShop;

public interface ISettings
{
    
    public TbSettings GetAllSeting();
    public bool Save(TbSettings settings);
}
