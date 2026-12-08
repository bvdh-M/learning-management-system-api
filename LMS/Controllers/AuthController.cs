using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMS.Dtos.Auth;
using LMS.Services.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly IAntiforgery _antiforgery;

        public AuthController(IAuthService authService, IAntiforgery antiforgery)
        {
            _authService = authService;
            _antiforgery = antiforgery;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            if (!result.Succeeded)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Registration failed.",
                    Detail = "The account could not be created. Review the submitted values and try again."
                });
            }

            return StatusCode(StatusCodes.Status201Created);
        }

        
        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginRequest request, [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {

            if (string.IsNullOrWhiteSpace(csrfToken) || !await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            var result = await _authService.LoginAsync(request);

            if (!result.Succeeded)
            {
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Sign-in failed.",
                    Detail = "The supplied email or password is invalid."
                });

            }

            return Ok();

        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            if (string.IsNullOrWhiteSpace(csrfToken) ||
                !await _antiforgery.IsRequestValidAsync(HttpContext))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid anti-forgery token.",
                    Detail = "A valid anti-forgery token is required."
                });
            }

            await _authService.LogoutAsync();
            return NoContent();
        }

        [HttpGet("csrf-token")]
        public IActionResult GetCsrfToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            Response.Headers["Cache-Control"] = "no-store";

            return Ok(new { requestToken = tokens.RequestToken });
        }
    }
}

