using CompanyResourcesManager.Data;
using CompanyResourcesManager.Models;
using CompanyResourcesManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyResourcesManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(
            AppDbContext context,
            JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] CompanyResourcesManager.Models.RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(
                u => u.Username == request.Username ||
                     u.Email == request.Email))
            {
                return BadRequest(new
                {
                    message = "Username or email already exists."
                });
            }

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Role = "User"
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Registration successful."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] CompanyResourcesManager.Models.LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(
                u => u.Username == request.Username);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                username = user.Username,
                role = user.Role
            });
        }
    }
}