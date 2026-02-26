namespace LapShop;

public interface IRolePermission
{
    public VmRolePermission RolePermissionGet(string? roleId);
    public bool SaveRolePermission(VmRolePermission vmRolePermission, string roleId);
}
