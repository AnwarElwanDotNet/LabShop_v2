using LapShop.Entities;

namespace LapShop;

public class VmHomePage
{
    public VmHomePage()
    {
        listAllItems = new List<VwItem>();
        listRecommendedItems = new List<VwItem>();
        listNewItems = new List<VwItem>();
        listFreeDevivry = new List<VwItem>();
        listCategories = new List<TbCategory>();
        listSlider = new List<TbSlider>();
        Settings = new TbSettings();

    }
    public List<VwItem> listAllItems;
    public List<VwItem> listRecommendedItems;
    public List<VwItem> listNewItems;
    public List<VwItem> listFreeDevivry;
    public List<TbCategory> listCategories;
    public List<TbSlider> listSlider;
    public TbSettings Settings { get; set; }
}
