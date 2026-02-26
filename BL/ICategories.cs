using LapShop.Entities;

namespace LapShop;
public interface ICategories
{
    public List<TbCategory> GetAllCategories();
    public TbCategory EditById(int? id);
    public Task<bool> Save(CategoryVM category, List<IFormFile> Files);
    public bool Delete(int? id);
    public List<TbCategory> GetAllCategoriesSimple();
}
