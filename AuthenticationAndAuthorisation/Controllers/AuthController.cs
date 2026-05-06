using AuthenticationAndAuthorisation.Helpers;
using AuthenticationAndAuthorisation.Models;
using AuthenticationAndAuthorisation.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace AuthenticationAndAuthorisation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EcommerceContext _context;
        private readonly JwtService _jwtService;

        public AuthController(EcommerceContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized("Invalid email");

            if (user.PasswordHash != request.Password)
            {
                return Unauthorized("Invalid password");
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                Token = token,
                User = user.Email,
                Role = user.Role
            });
        }
    
}
    }


