using System;
using LMS.Dtos.Auth;
using Microsoft.AspNetCore.Identity;

namespace LMS.Services.Auth
{
	public interface IAuthService
	{
        Task<IdentityResult> RegisterAsync(RegisterRequest request);
        Task<SignInResult> LoginAsync(LoginRequest request);
        Task LogoutAsync();
    }
}

