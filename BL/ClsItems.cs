using LapShop.Entities;
using Microsoft.EntityFrameworkCore;
namespace LapShop;


public class ClsItems : IItems
{
    private readonly LapShopDbContext _context;
    public ClsItems(LapShopDbContext context)
    {
        _context = context;
    }
    public List<TbItem> GetItems()
    {
        try
        {

            var Items = _context.TbItems.Where(a => a.CurrentState == 1).ToList();
            return Items;
        }
        catch
        {
            return new List<TbItem>();

        }
    }

    public List<VwItemsCategories> GetAllItems(int? CategoryId)
    {
        try
        {
            var listItems = _context.VwItemsCategories.Where(a => (a.CategoryId == CategoryId)
            || (CategoryId == null) || (CategoryId == 0)).ToList();
            return listItems;

        }
        catch
        {
            return new List<VwItemsCategories>();
        }
    }
    public TbItem EditById(int? id)
    {
        try
        {
            var Items = _context.TbItems.FirstOrDefault(a => a.ItemId == id && a.CurrentState == 1);
            return Items;
        }
        catch
        {
            return new TbItem();
        }
    }

    public List<VwItem> GetRecommendedItems(int id)
    {
        try
        {
           var item = EditById(id);
           var recommendedItems = _context.VwItems.Where
           (a=>a.SalesPrice > item.SalesPrice - 150 && 
           a.SalesPrice < item.SalesPrice + 150
            && a.CurrentState == 1).OrderByDescending(a=>a.CreatedDate).ToList();
            return recommendedItems;
         
        }
        catch
        {
            return new List<VwItem>();
            
        }
    }

    public async Task<bool> SaveItems(VwItem items, List<IFormFile>? Files)
    {
        try
        {
            if (items.ItemId == 0)
            {


                var newItems = new TbItem()
                {
                    ItemName = items.ItemName,
                    SalesPrice = items.SalesPrice,
                    PurchasePrice = items.PurchasePrice,
                    CategoryId = items.CategoryId,
                    CreatedDate = DateTime.Now,
                    CreatedBy = "Ali",
                    CurrentState = 1,
                    UpdatedBy = "Ali",
                    UpdatedDate = DateTime.Now,
                    Gpu = items.Gpu,
                    HardDisk = items.HardDisk,
                    ItemTypeId = items.ItemTypeId,
                    Processor = items.Processor,
                    RamSize = items.RamSize,
                    ScreenReslution = items.ScreenReslution,
                    ScreenSize = items.ScreenSize,
                    Weight = items.Weight,
                    OsId = items.OsId,
                };

                if (Files != null && Files.Count > 0)
                {
                    newItems.ImageName = await Helper.UploadImage(Files, "Items");
                }
                _context.TbItems.Add(newItems);
                return true;
            }
            else
            {
                var edit = _context.TbItems.FirstOrDefault(a => a.ItemId == items.ItemId);
                if (edit == null)
                {
                    return false;
                }
                edit.ItemName = items.ItemName;
                edit.SalesPrice = items.SalesPrice;
                edit.PurchasePrice = items.PurchasePrice;
                edit.CategoryId = items.CategoryId;
                edit.CreatedDate = DateTime.Now;
                edit.CreatedBy = "Ali";
                edit.CurrentState = 1;
                edit.UpdatedBy = "Ali";
                edit.UpdatedDate = DateTime.Now;
                edit.Gpu = items.Gpu;
                edit.HardDisk = items.HardDisk;
                edit.ItemTypeId = items.ItemTypeId;
                edit.Processor = items.Processor;
                edit.RamSize = items.RamSize;
                edit.ScreenReslution = items.ScreenReslution;
                edit.ScreenSize = items.ScreenSize;
                edit.Weight = items.Weight;
                edit.OsId = items.OsId;

                if (Files != null && Files.Count > 0)
                {
                    if (!string.IsNullOrEmpty(edit.ImageName))
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/Items", edit.ImageName);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                    edit.ImageName = await Helper.UploadImage(Files, "Items");
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }




    public bool Delete(int? id)
    {
        try
        {
            var dell = _context.TbItems.FirstOrDefault(a => a.ItemId == id);
            dell.CurrentState = 0;
            _context.Entry(dell).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<VwItem> GetAllItemsInHomePage()
    {
        try
        {
            var Items = _context.VwItems.
            Where(a => a.CurrentState == 1 && !string.IsNullOrEmpty(a.ItemName)).ToList();
            return Items;
        }
        catch
        {
            return new List<VwItem>();
        }
    }

    public VwItem GetItemById(int? id)
    {
        try
        {
            var Items = _context.VwItems.FirstOrDefault(a => a.ItemId == id);
            return Items;
        }
        catch

        {
            return new VwItem();
        }
    }
}
