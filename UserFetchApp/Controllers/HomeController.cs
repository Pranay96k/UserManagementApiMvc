using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using UserFetchApp.Models;

namespace UserFetchApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public HomeController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FetchUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = _httpClientFactory.CreateClient("UserApi");

                var requestBody = new { Username = model.Username };
                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/UserApi/GetUser", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var userResult = JsonSerializer.Deserialize<UserResultViewModel>(responseJson, options);

                    ViewBag.UserResult = userResult;
                    ViewBag.IsFound = true;
                }
                else
                {
                    ViewBag.IsFound = false;
                    ViewBag.ErrorMessage = "Invalid Username/Password";
                }
            }
            catch
            {
                ViewBag.IsFound = false;
                ViewBag.ErrorMessage = "Unable to connect to the API. Make sure the User Management API is running.";
            }

            return View(model);
        }
    }
}
