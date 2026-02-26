using LapShop.Entities;

namespace LapShop;

public interface IItems
{
    public List<TbItem> GetItems();
    public List<VwItemsCategories> GetAllItems(int? CategoryId);
    public TbItem EditById(int? id);
    public List<VwItem> GetRecommendedItems(int id);

    public VwItem GetItemById(int? id);
    public Task<bool> SaveItems(VwItem items, List<IFormFile>? Files);
    public bool Delete(int? id);
    public List<VwItem> GetAllItemsInHomePage();
}
