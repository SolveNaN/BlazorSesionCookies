using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlazorSesionCookies.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SesionController : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(Usuario usuario)
        {
            // 1. Validar usuario en BD
            var user = ValidarUsuario(usuario);
            if (user == null)
                return Unauthorized();

            // 2. Crear claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Nombre),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Role, user.Rol)
    };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            // 3. Crear cookie
            await HttpContext.SignInAsync(
                "Cookies",
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

            return Ok();
        }

        private Usuario ValidarUsuario(Usuario usuario)
        {

            usuario.Id = 1;
            usuario.Nombre = "Dago Sherman";
            usuario.Rol = "admin";
            usuario.Cuenta = "mi cuenta";
            usuario.Password = "clavesecreta";
            return usuario;
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return Ok();
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            if (User?.Identity?.IsAuthenticated ?? false)
            {
                var usuario = new Usuario
                {
                    Id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                    Nombre = User.FindFirstValue(ClaimTypes.Name),
                    Rol = User.FindFirstValue(ClaimTypes.Role),
                    Cuenta = User.FindFirst("Cuenta")?.Value // si agregas este claim en login
                };

                return Ok(usuario);
            }

            return Unauthorized();
        }


        public class Usuario
        {
            public int Id { get; set; }
            public string? Nombre { get; set; }
            public string? Rol { get; set; }
            public string? Cuenta { get; set; }//Correo, cedula, cadena unica, telefono...
            public string? Password { get; set; }
        }
    }
}
