using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapShop.Migrations
{
    /// <inheritdoc />
    public partial class AddViewItemsCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
migrationBuilder.Sql(@"
CREATE VIEW VwItemsCategories AS
SELECT 
    dbo.TbItems.ItemName,
    dbo.TbItems.SalesPrice,
    dbo.TbItems.CategoryId,
    dbo.TbItems.ItemId,
    dbo.TbItems.OsId,
    dbo.TbItems.Gpu,
    dbo.TbItems.HardDisk,
    dbo.TbItems.ItemTypeId,
    dbo.TbItems.Processor,
    dbo.TbItems.RamSize,
    dbo.TbItems.ScreenReslution,
    dbo.TbItems.ScreenSize,
    dbo.TbItems.Weight,
    dbo.TbItems.PurchasePrice,
    dbo.TbItems.ImageName,
    dbo.TbCategories.CategoryName
FROM dbo.TbItems
INNER JOIN dbo.TbCategories 
    ON dbo.TbItems.CategoryId = dbo.TbCategories.CategoryId;
");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
