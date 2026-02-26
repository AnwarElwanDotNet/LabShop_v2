using LapShop;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Area("Admin")]
    public class RolesPermissionController : Controller
    {
        // GET: RolesPermissionController
        IRolePermission _ClsRoles;
        public RolesPermissionController(IRolePermission role)
        {
            _ClsRoles = role;
        }
        public ActionResult List()
        {
            return View(_ClsRoles.RolePermissionGet(null));
        }

        [HttpPost]
        public ActionResult Save(VmRolePermission vmRolePermission, string roleId)
        {
            if (!ModelState.IsValid)
            {
                return View("List");
            }
            _ClsRoles.SaveRolePermission(vmRolePermission,roleId);
            return RedirectToAction("List");
        }
    }
}
