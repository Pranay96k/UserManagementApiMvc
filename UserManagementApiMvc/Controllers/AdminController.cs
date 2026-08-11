using Microsoft.AspNetCore.Mvc;
using UserManagementApiMvc.DataAccess;

namespace UserManagementApiMvc.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserRepository _userRepository;

        public AdminController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult UserList()
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            var users = _userRepository.GetAllUsers();
            return View(users);
        }

        [HttpPost]
        public IActionResult ToggleStatus(int id, bool enable)
        {
            string role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            _userRepository.ToggleUserStatus(id, enable);
            return RedirectToAction("UserList");
        }
    }
}
