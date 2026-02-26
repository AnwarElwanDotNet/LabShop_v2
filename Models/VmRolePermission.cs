using LapShop;
using LapShop.Entities;

public class VmRolePermission
{
    public VmRolePermission()
    {
        Roles = new List<ApplicationRole>();
        Forms = new List<TbForms>();
        Permission = new List<TbPermissions>();
    }

    LapShopDbContext _Context;
    public VmRolePermission(LapShopDbContext context)
    {
        _Context = context;
        Forms = new List<TbForms>();
        Permission = new List<TbPermissions>();
        Roles = new List<ApplicationRole>();
        Permissions = new Dictionary<string, Dictionary<string, bool>>();
    }

    public List<ApplicationRole> Roles { get; set; }
    public List<TbForms> Forms { get; set; }
    public List<TbPermissions> Permission { get; set; }
    public Dictionary<string,Dictionary<string,bool>> Permissions { get; set; }
}
