using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RoyalVilla.DTO;
using RoyalVillaWeb.Models;
using RoyalVillaWeb.Services.IServices;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Principal;

namespace RoyalVillaWeb.Controllers
{
    public class AuthController : Controller 
    {

        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public AuthController(IAuthService authService, IMapper mapper)
        {

            _authService = authService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequestDTO loginRequestDTO)
        {
            try
            {

                var response = await _authService.LoginAsync<ApiResponse<LoginResponseDTO>>(loginRequestDTO);//we pass token here. Villa service is dynamic and flexible
                if (response != null && response.Success && response.Data != null)
                {

                    LoginResponseDTO model = response.Data;
                    var handler = new JwtSecurityTokenHandler();
                    var jwt = handler.ReadJwtToken(model.Token);


                    var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                    //has a built in mechanism for handling authentication that will automatically sign in the user and also sign out the user.
                    identity.AddClaim(new Claim(ClaimTypes.Email, jwt.Claims.FirstOrDefault(c => c.Type == "email").Value));
                    identity.AddClaim(new Claim(ClaimTypes.Role, jwt.Claims.FirstOrDefault(c => c.Type == "role").Value));
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    HttpContext.Session.SetString("JWTToken", model.Token);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occurred: {ex.Message}";
            }
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegistrationRequestDTO { Email = string.Empty, Name = string.Empty, Password = string.Empty, Role = "Customer"});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistrationRequestDTO registerRequestDTO)
        {
            try
            {

                ApiResponse<UserDTO> response = await _authService.RegisterAsync<ApiResponse<UserDTO>>(registerRequestDTO);//we pass token here. Villa service is dynamic and flexible
                if (response != null && response.Success && response.Data != null)
                {
                    TempData["success"] = "Registration successful. Please log in.";
                    return RedirectToAction("Login");
                }
                else
                {
                    TempData["error"] = response?.Message ?? "An error occurred during registration. Please try again";
                    return View(registerRequestDTO);
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = $"An error occurred: {ex.Message}";
            }
            return View(registerRequestDTO);

        }

        public IActionResult AccessDenied()
        {

            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
