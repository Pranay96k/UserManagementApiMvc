using Microsoft.AspNetCore.Mvc;
using UserManagementApiMvc.DataAccess;
using UserManagementApiMvc.Models;
using UserManagementApiMvc.Services;

namespace UserManagementApiMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly EmailService _emailService;

        public AccountController(UserRepository userRepository, EmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_userRepository.IsUsernameExists(model.Username))
            {
                ModelState.AddModelError("Username", "This email is already registered");
                return View(model);
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            string verificationToken = Guid.NewGuid().ToString();

            _userRepository.RegisterUser(
                model.Name,
                model.Username,
                passwordHash,
                model.Language,
                model.MobileNumber,
                verificationToken);

            string verificationLink = Url.Action("VerifyEmail", "Account",
                new { token = verificationToken }, Request.Scheme);

            try
            {
                _emailService.SendVerificationEmail(
                    model.Username, model.Name, model.Language, verificationLink);
            }
            catch
            {
            }

            TempData["SuccessMessage"] = "Registration successful! Please check your email to verify your account.";
            TempData["VerificationLink"] = verificationLink;
            return RedirectToAction("RegistrationSuccess");
        }

        public IActionResult RegistrationSuccess()
        {
            return View();
        }

        public IActionResult VerifyEmail(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Message = "Invalid verification link.";
                ViewBag.IsSuccess = false;
                return View();
            }

            bool result = _userRepository.VerifyEmail(token);

            if (result)
            {
                ViewBag.Message = "Your account has been verified. Click here to login";
                ViewBag.IsSuccess = true;
            }
            else
            {
                ViewBag.Message = "Invalid or expired verification link.";
                ViewBag.IsSuccess = false;
            }

            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _userRepository.ValidateLogin(model.Username, model.Password);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", result.UserId);
            HttpContext.Session.SetString("UserRole", result.Role);
            HttpContext.Session.SetString("Username", model.Username);

            if (result.Role == "Admin")
                return RedirectToAction("UserList", "Admin");

            return RedirectToAction("UserDetails");
        }

        public IActionResult UserDetails()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var model = _userRepository.GetUserDetails(userId.Value);
            if (model == null)
                return RedirectToAction("Login");

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
