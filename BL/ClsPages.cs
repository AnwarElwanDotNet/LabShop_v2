using LapShop.Entities;

namespace LapShop.BL
{
    public class ClsPages : IPages
    {
        LapShopDbContext dbContext;
        public ClsPages(LapShopDbContext context)
        {
            dbContext  = context;
        }
        public List<TbPages> GelAllPages()
        {
            try
            {
                var pages = dbContext.TbPages.ToList();
                if(pages == null)
                {
                    return new List<TbPages> ();
                }

                return pages;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<TbPages>();
            }

        }

        public TbPages GetById(int id)
        {
            try
            {
                var page = dbContext.TbPages.FirstOrDefault(p=>p.PageId == id);
                if(page == null)
                {
                    return new TbPages();
                }

                return page;
            }
            catch (Exception ex){
                Console.WriteLine(ex.Message);
                return new TbPages();
            }

        }
    }
}
