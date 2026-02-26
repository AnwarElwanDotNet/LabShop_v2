# LapShop Project

## Project Overview
**LapShop** is an online store for laptops and accessories.  
The project allows managing products, categories, item types, operating systems, and displaying products on the homepage.  
It also includes a **shopping cart** feature for users to add products and calculate totals.

---

## Technologies Used
- Programming Language: **C#**
- Framework: **ASP.NET Core MVC**
- ORM: **Entity Framework Core**
- Database: **SQL Server** (18 tables)
- Frontend: HTML, CSS, JavaScript
- External Libraries: **Newtonsoft.Json** (for JSON handling, e.g., saving the shopping cart in cookies)

---

## Project Structure

### Areas
- **Admin**
  - Controllers:
    - `CategoriesController`: Manage categories (CRUD + image upload)
    - `ItemsController`: Manage products (CRUD + filtering + image upload)
    - `HomeController`: Admin dashboard
  - Views for all Admin Controllers

### General Controllers
- `HomeController`: User homepage, displaying new items, recommended items, and offers.
- `ItemsController`: Product details, images, and recommended items.
- `OrderController`: Shopping cart management and adding products.

### Services / Classes
- `ClsCategories` / `ICategories`
- `ClsItems` / `IItems`
- `ClsItemImage` / `IItemImages`
- `ClsItemsType` / `IItemsType`
- `ClsOs` / `IOS`
- `ClsSettings` / `ISettings`

### Models
- Core tables: `TbCategory`, `TbItem`, `TbItemType`, `TbO`, `TbItemImage`, `TbSettings`, plus 12 more tables (total 18 tables)
- ViewModels (VMs):  
  - `VmHomePage`  
  - `VmItemDetails`  
  - `CategoryVM`  
  - `VwItem`  
  - `VwItemsCategories`

### Shopping Cart
- `ShopingCart` and `ShopingCartItem` for storing cart items and calculating totals.

---

## How to Run
1. Import the SQL Server database (18 tables).  
2. Update the **Connection String** in `appsettings.json` to match your environment.  
3. Run the project using Visual Studio or VS Code:
   ```bash
   dotnet run
