using Microsoft.AspNetCore.Identity;

namespace LapShop;

public class ApplicationRole : IdentityRole
{
    public string RolePermission { get; set; } = null!;

}
