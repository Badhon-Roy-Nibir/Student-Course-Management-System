using EF55618Api.Data;
using EF55618Api.DTOS;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EF55618Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(FinalContext _context) : ControllerBase
    {
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO model)
        {

            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }

            var user = _context.Users.FirstOrDefault(e => e.Username == model.Username
            && e.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("Username", "Invalid Username or Password");
                return BadRequest(ModelState);
            }

            var claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.Role, user.Role));

            var identity = new ClaimsIdentity(claims, "MyApi");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyApi", principal);
            return Ok("Login Succefully");

        

    }
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Ok("Logout Successfully");
        }

    }
}
