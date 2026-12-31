//using Newtonsoft.Json;
//using System.Text;

//namespace MVC_CM.Service
//{
//    public class AuthService
//    {
//        private readonly HttpClient _httpClient;

//        public AuthService(HttpClient httpClient)
//        {
//            _httpClient = httpClient;
//        }
//        public async Task<string?> AuthenticateUserAsync(string username, string password, string email, string? role = null)
//        {
//            var requestData = new
//            {
//                UserName = username,
//                Password = password,
//                Role = role,
//                Email = email
//            };

//            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

//            HttpResponseMessage response = await _httpClient.PostAsync("https://localhost:7299/api/User/login", content);

//            if (response.IsSuccessStatusCode)
//            {
//                return await response.Content.ReadAsStringAsync();
//            }

//            return null;
//        }
//    }
//}


using Newtonsoft.Json;
using System.Text;

namespace MVC_CM.Service
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // signature: username, password, email, role (role optional)
        public async Task<string?> AuthenticateUserAsync(string username, string password, string email, string? role = null)
        {
            // 👇 these names MUST match API's UserLoginModel
            var requestData = new
            {
                FullName = username,
                Email = email,
                PasswordHash = password,
                UserType = role
            };

            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://localhost:7299/api/User/login", content);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadAsStringAsync();

            // Return null lets controller show error & stay on login page
            return null;
        }
    }
}

