////using Microsoft.AspNetCore.Mvc;
////using MVC_CM.Service; // ✅ Your AuthService namespace
////using Newtonsoft.Json;
////using Microsoft.AspNetCore.Http; // ✅ For IHttpContextAccessor

////namespace MVC_CM.Controllers
////{
////    public class LoginController : Controller
////    {
////        private readonly AuthService _authService; // ✅ Auth service
////        private readonly IHttpContextAccessor _httpContextAccessor; // ✅ Session access

////        public LoginController(AuthService authService, IHttpContextAccessor httpContextAccessor)
////        {
////            _authService = authService;
////            _httpContextAccessor = httpContextAccessor;
////        }

////        [HttpGet]
////        public IActionResult Login() => View();

////        [HttpPost]
////        public async Task<IActionResult> Login(string Username, string Password, string Role, string Email)
////        {
////            // ✅ Call AuthService for authentication
////            var jsonData = await _authService.AuthenticateUserAsync(Username, Password, Role, Email);

////            // ❌ If authentication fails
////            if (jsonData == null)
////            {
////                ViewBag.Error = "Invalid credentials.";
////                return View();
////            }

////            // ✅ Deserialize JSON response
////            var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(jsonData);
////            string token = data["token"];
////           // string role = data.ContainsKey("role") ? data["role"] : null; // ✅ Extract role if provided

////            // ❌ If token is empty, login failed
////            if (string.IsNullOrEmpty(token))
////            {
////                ViewBag.Error = "Invalid credentials.";
////                return View();
////            }

////            // ✅ Store token & role in session
////            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
////            _httpContextAccessor.HttpContext.Session.SetString("UserRole", Role);


////            // ✅ Redirect based on role
////            //if (role == "Owner")
////            //    return RedirectToAction("Index", "Inventory");
////            //else if (role == "Manager")
////            //    return RedirectToAction("Index", "KitchenOrder");
////            //else if (role == "Chef")
////            //    return RedirectToAction("Index", "Payment");
////            //else if (role == "Staff")
////            //    return RedirectToAction("Index", "OrderItem");
////            //else if (role == "Customer")
////            //    return RedirectToAction("Index", "Order");

////            // 🔹 Default case: role not recognized
////            return RedirectToAction("Index", "User");
////        }

////    }
////}

//using Microsoft.AspNetCore.Mvc;
//using MVC_CM.Service;
//using Newtonsoft.Json;

//namespace MVC_CM.Controllers
//{
//    public class LoginController : Controller
//    {
//        private readonly AuthService _authService;
//        private readonly IHttpContextAccessor _httpContextAccessor;

//        public LoginController(AuthService authService, IHttpContextAccessor httpContextAccessor)
//        {
//            _authService = authService;
//            _httpContextAccessor = httpContextAccessor;
//        }

//        [HttpGet]
//        public IActionResult Login() => View();

//        [HttpPost]
//        public async Task<IActionResult> Login(string Username, string Password, string Role, string Email)
//        {
//            // ❗ pass (username, password, email, role) — not (role, email)
//            var jsonData = await _authService.AuthenticateUserAsync(Username, Password, Email, Role);

//            if (jsonData == null)
//            {
//                ViewBag.Error = "Invalid credentials.";
//                return View();
//            }

//            // parse { token, user: { fullName, email, userTypeName } }
//            dynamic data = JsonConvert.DeserializeObject(jsonData)!;
//            string token = data.token;
//            string resolvedRole = data.user?.userTypeName ?? Role; // prefer role from API

//            if (string.IsNullOrEmpty(token))
//            {
//                ViewBag.Error = "Invalid credentials.";
//                return View();
//            }

//            _httpContextAccessor.HttpContext!.Session.SetString("JWTToken", token);
//            _httpContextAccessor.HttpContext!.Session.SetString("UserRole", resolvedRole);

//            var role = resolvedRole.ToString();
//            if (role == "Owner")
//                return RedirectToAction("Index", "Admin");
//            //else if (role == "Manager")
//            //    return RedirectToAction("Index", "Manager");
//            //else if (role == "Chef")
//            //    return RedirectToAction("Index", "Chef");
//            else if (role == "Staff")
//                return RedirectToAction("Index", "Staff");
//            else if (role == "Customer")
//                return RedirectToAction("Index", "Customer");

//            // 🔹 default: no role found
//            return RedirectToAction("Index", "Home");
//        }
//        //var role = HttpContext.Session.GetString("UserRole");

//        //if (role == "Admin")
//        //    ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
//        //else if (role == "Staff")
//        //    ViewData["Layout"] = "~/Views/Shared/_StaffLayout.cshtml";
//        //else if (role == "Customer")
//        //    ViewData["Layout"] = "~/Views/Shared/_CustomerLayout.cshtml";

//        //return View();

//    }
//}


using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MVC_CM.Service;
using Newtonsoft.Json;
using System.Security.Claims;

namespace MVC_CM.Controllers
{
    public class LoginController : Controller
    {
        private readonly AuthService _authService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginController(AuthService authService, IHttpContextAccessor httpContextAccessor)
        {
            _authService = authService;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Login() => View();
        [HttpPost]
        public async Task<IActionResult> Login(string Username, string Password, string Role, string Email)
        {
            // Call AuthService
            var jsonData = await _authService.AuthenticateUserAsync(Username, Password, Email, Role);

            if (jsonData == null)
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            // parse { token, user: { fullName, email, userTypeName } }
            dynamic data = JsonConvert.DeserializeObject(jsonData)!;
            string token = data.token;
            string resolvedRole = data.user?.userTypeName ?? Role;

            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            // ✅ Build Claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, Username),
        new Claim(ClaimTypes.Role, resolvedRole),   // <-- now User.IsInRole("Admin") works
        new Claim("JWTToken", token)                // optional, keep token in claims
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // ✅ Sign the user in
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Redirect based on role
            var role = resolvedRole.ToString();
            if (role == "Owner")
                return RedirectToAction("Index", "Admin");
            else if (role == "Staff")
                return RedirectToAction("Index", "Staff");
            else if (role == "Customer")
                return RedirectToAction("Index", "Customer");

            return RedirectToAction("Index", "Home");
        }
    }
}

