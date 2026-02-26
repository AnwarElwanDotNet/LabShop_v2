using System.Linq;
using System.Text.Json;
using LapShop.Entities;

namespace LapShop;

public class ClsRolesPermission : IRolePermission
{
    LapShopDbContext _Context;
    public ClsRolesPermission(LapShopDbContext context)
    {
        _Context = context;
    }
    public VmRolePermission RolePermissionGet(string? roleId)
    {
        var Model = new VmRolePermission();
        try
        {
            if (string.IsNullOrEmpty(roleId))
            {
                Model.Roles = _Context.Roles.ToList();
            }
            else
            {
                var role = _Context.Roles.FirstOrDefault(r => r.Id == roleId);
                Model.Roles = new List<ApplicationRole>();
                if (role != null)
                    Model.Roles.Add(role);
            }
            Model.Forms = _Context.TbForms.ToList();
            Model.Permission = _Context.TbPermissions.ToList();
            return Model;
        }
        catch
        {
            return new VmRolePermission();
        }
    }

    public bool SaveRolePermission(VmRolePermission vmRolePermission, string roleId)
    {
        try
        {
            var role = _Context.Roles.Find(roleId);
            if (role == null)
            {
                return false;
            }

            var Json = JsonSerializer.Serialize(new { items = vmRolePermission.Permissions});

            role.RolePermission = Json;
            _Context.SaveChanges();
            return true;

        }
        catch
        {
            return false;
        }
    }

}
