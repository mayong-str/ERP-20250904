using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers
{
    public class ManagementController : Controller
    {
        [HttpPost]
        public IActionResult Index(string username, string password, string loginType)
        {
            if (loginType == "admin")
            {
                return View("Index");
            }
            else
            {
                return View("Index1");
            }
        }
    }
}
