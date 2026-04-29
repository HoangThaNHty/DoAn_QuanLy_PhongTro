using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Helpers;
using QLPhongTro.Models.Entities;
using QLPhongTro.Models.ViewModels.Account;

namespace QLPhongTro.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public AuthApiController(
            ApplicationDbContext context,
            IConfiguration config,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _config = config;
            _userManager = userManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            var user = await _userManager.FindByNameAsync(model.Username);
            if (user == null) return Unauthorized("Sai tài khoản hoặc mật khẩu");

            if (!await _userManager.CheckPasswordAsync(user, model.Password))
                return Unauthorized("Sai mật khẩu");

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            var jwtHelper = new JwtHelper(_config);
            var token = jwtHelper.GenerateToken(user, role);

            return Ok(new { token });
        }
    }
}
