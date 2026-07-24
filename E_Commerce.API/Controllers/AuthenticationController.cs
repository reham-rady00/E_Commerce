using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.LoginAsync(loginDto , ct));
        }

        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.RegisterAsync(registerDto, ct));
        }

        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email, CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.CheckEmailExistsAsync(email, ct));
        }

        [HttpGet("currentuser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct)
        {
            //var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException("no email claim found");
            //return ToActionResult( await _authenticationService.GetCurrentUserAsync(email, ct));
            return ToActionResult( await _authenticationService.GetCurrentUserAsync(GetEmailFromToken(), ct));
        }


        [HttpGet("address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress(CancellationToken ct)
        {
            //var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException("no email claim found");
            //return ToActionResult(await _authenticationService.GetUserAddressAsync(email, ct));
            return ToActionResult(await _authenticationService.GetUserAddressAsync(GetEmailFromToken(), ct));
        }

        [HttpPut("address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> UpdateUserAddress(AddressDto address, CancellationToken ct)
        {
            return ToActionResult(await _authenticationService.UpSertUserAddressAsync(GetEmailFromToken(), address, ct));
        }
    }
}
