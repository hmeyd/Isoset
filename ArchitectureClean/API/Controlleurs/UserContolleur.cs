using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ArchitectureClean.Domain.Entities;
using ArchitectureClean.Application.DTOs;
using ArchitectureClean.Application.Services;
using ArchitectureClean.Infrastructure;
using System.Linq;
using ArchitectureClean.Infrastructure.Data;
using ArchitectureClean.Domain.Interfaces;




namespace ArchitectureClean.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly AppDbContext _context;
        public UserController(IAuthService authService, AppDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpPost("registre")]
        public IActionResult Register([FromBody] UserDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
            {
                return BadRequest(new { message = "Cet email est déjà utilisé." });
            }

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = _authService.HashPassword(dto.Password),
                Role = dto.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "Utilisateur créé avec succès !" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized(new { message = "Email introuvable." });

            if (!_authService.VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Mot de passe incorrect." });

            string token = _authService.GenerateJwtToken(user);

            return Ok(new
            {
                message = "Connexion réussie",
                token
            });
        }
    }
}
