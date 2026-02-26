using LapShop.Entities;

namespace LapShop;

public interface IItemImages
{
  public List<TbItemImage> GetImagesByItemId(int id);
}
