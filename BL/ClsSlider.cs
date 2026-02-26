using LapShop.Entities;

namespace LapShop.BL
{
    public class ClsSlider : ISlider
    {
        LapShopDbContext dbContext;
        public ClsSlider(LapShopDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public List<TbSlider> GetAllSlider()
        {
            try
            {
                var slider = dbContext.TbSliders.ToList();
                if (slider == null)
                {
                    return new List<TbSlider>();
                }

                return slider;

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                return new List<TbSlider>();

            }
        }
    }
}
