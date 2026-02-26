using LapShop.Entities;

namespace LapShop.BL
{
    public interface IPages
    {
        public List<TbPages> GelAllPages();
        public TbPages GetById(int id);
    }
}
