using LapShop.Entities;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace LapShop;

public class ClsCategories : ICategories
{
    private readonly LapShopDbContext _context;
    public ClsCategories(LapShopDbContext context)
    {
        _context = context;
    }
    public List<TbCategory> GetAllCategories()
    {
        try
        {

            var Categories =
            _context.TbCategories
            .AsNoTracking().
            Where(a => a.CurrentState == 1)
            .Include(i => i.TbItems).ToList();
            return Categories;
        }
        catch
        {
            return new List<TbCategory>();
        }
    }

    public TbCategory EditById(int? id)
    {
        try
        {
            var Categories =
             _context.TbCategories.
             AsNoTracking().
             FirstOrDefault(a => a.CategoryId == id && a.CurrentState == 1);
            return Categories;
        }
        catch
        {
            return new TbCategory();
        }
    }

    public async Task<bool> Save(CategoryVM category, List<IFormFile>? Files)
    {
        try
        {
            TbCategory newCategory;

            if (category.CategoryId == 0)
            {

                newCategory = new TbCategory
                {
                    CategoryName = category.CategoryName,
                    ShowInHomePage = category.ShowInHomePage,
                    CreatedBy = "System",
                    CreatedDate = DateTime.Now,
                    CurrentState = 1,
                    UpdatedBy = "System",
                    UpdatedDate = DateTime.Now
                };

                if (Files != null && Files.Count > 0)
                {
                    newCategory.ImageName = await Helper.UploadImage(Files, "Categories");
                }

                _context.TbCategories.Add(newCategory);

            }
            else
            {
                var Edit = _context.TbCategories.FirstOrDefault(a => a.CategoryId == category.CategoryId);
                if (Edit == null)
                {
                    return false;
                }
                Edit.CategoryName = category.CategoryName;
                Edit.ShowInHomePage = category.ShowInHomePage;
                Edit.UpdatedBy = "System";
                Edit.UpdatedDate = DateTime.Now;
                Edit.CurrentState = 1;

                if (Files != null && Files.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Edit.ImageName))
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/Categories", Edit.ImageName);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                    Edit.ImageName = await Helper.UploadImage(Files, "Categories");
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
            if (id == null) return false;

            var category = _context.TbCategories.FirstOrDefault(c => c.CategoryId == id
            && c.CurrentState == 1);
            if (category == null) return false;

            // التحقق من وجود عناصر مرتبطة
            bool hasItems = _context.TbItems.Any(i => i.CategoryId == category.CategoryId);
            if (hasItems)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(category.ImageName))
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Uploads/Categories", category.ImageName);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            category.CurrentState = 0;
            _context.Entry(category).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

            _context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }


    public List<TbCategory> GetAllCategoriesSimple()
    {
        try
        {
            var categories = _context.TbCategories
            .AsNoTracking().
            Where(a => a.CurrentState == 1).ToList();
            return categories;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            return new List<TbCategory>();
        }
    }

}
