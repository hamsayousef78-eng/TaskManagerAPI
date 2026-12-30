using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
         
            //انشاء المستخدم الجديد
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };
            //تسجيل المستخدم في قاعده البيانات
            var result=await _userManager.CreateAsync(user,dto.Password);

            if (!result.Succeeded)
            {
               return BadRequest(result.Errors);//فشل التسجيل
            }
            return Ok("User created");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            //بدور ع المستخدم في قاعده البيانات
            var user = await _userManager.FindByEmailAsync(dto.Email);//بيانات المستخدم كامله
            if(user==null)
            {
                return Unauthorized("Invalid email or password");
            }
            //بتاكد انه الباسورد صح
            var result = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!result)
            {
                return Unauthorized("Invalid email or password");
            }
            var token = _tokenService.CreateToken(user);
            return Ok(new { token });

        }
    }
}
