using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using RoyalVilla.DTO;
using RoyalVilla_API.Models;
using RoyalVilla_API.Services;

namespace RoyalVilla_API.Controllers
{
    [Route("api/auth")]
    [ApiVersionNeutral] //will have to display in all versions
    [ApiController]
    //if no version specified, will default to default version specified in Program.cs.

    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;
        public AuthController(IAuthService ia)
        {
            _authService = ia;
        }


        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<UserDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        //adding these tags will display in scalar what are the possible responses for API endpoint
        public async Task<ActionResult<ApiResponse<UserDTO>>> Register([FromBody]RegistrationRequestDTO registrationRequestDTO)
        {
            try
            {
                if (registrationRequestDTO == null)
                {

                    return BadRequest(ApiResponse<object>.BadRequest("Invalid registration request."));
                }

                if (await _authService.IsEmailExistsAsync(registrationRequestDTO.Email))
                {

                    return Conflict(ApiResponse<object>.Conflict($"User with email '{registrationRequestDTO.Email}' already exists."));
                }

                var user = await _authService.RegisterAsync(registrationRequestDTO);

                if (user == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Failed to register user."));
                }
                //auth service
                var response = ApiResponse<UserDTO>.CreatedAt(user, "User created successfully"); ;

                return CreatedAtAction(nameof(Register), response);
                //return Ok(await _db.Villa.ToListAsync());
            }
            catch (Exception ex)
            {

                var errorResponse = ApiResponse<object>.Error("An error occurred during registration.", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        //adding these tags will display in scalar what are the possible responses for API endpoint
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            try
            {
                if (loginRequestDTO == null)
                {

                    return BadRequest(ApiResponse<object>.BadRequest("Invalid registration request."));
                }

                var loginResponse = await _authService.LoginAsync(loginRequestDTO);

                if (loginResponse == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Login failed."));
                }
                //auth service
                var response = ApiResponse<LoginResponseDTO>.Ok(loginResponse, "Login successful."); ;

                return Ok(response);
                //return Ok(await _db.Villa.ToListAsync());
            }
            catch (Exception ex)
            {

                var errorResponse = ApiResponse<object>.Error("An error occurred during login.", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }
    }
}
