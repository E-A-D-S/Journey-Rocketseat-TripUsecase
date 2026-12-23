using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using WebApi.Application.Services;

namespace WebApi.Controllers
{
    /// <summary>
    /// Controller responsável pela autenticação na API.
    /// </summary>
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : Controller
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration) => _configuration = configuration;

        private static bool Matches(string? given, string expected) =>
            CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(given ?? string.Empty)),
                SHA256.HashData(Encoding.UTF8.GetBytes(expected)));

     /// <summary>
     /// Autentica um usuário com base no nome de usuário e senha fornecidos.
     /// </summary>
     /// <param name="username">Nome de usuário.</param>
     /// <param name="password">Senha.</param>
     /// <returns>Token de autenticação.</returns>
        [HttpPost]
        public IActionResult Auth(string username, string password)
        {
            var expectedUser = _configuration["Auth:Username"];
            var expectedPassword = _configuration["Auth:Password"];
            if (string.IsNullOrEmpty(expectedUser) || string.IsNullOrEmpty(expectedPassword))
                return Problem("Defina Auth__Username e Auth__Password no ambiente.", statusCode: 503);

            if (Matches(username, expectedUser) & Matches(password, expectedPassword))
            {
                var token = TokenService.GenerateToken(new Domain.Model.EmployeeAggregate.Employee());
                return Ok(token);
            }

            return BadRequest("username or password invalid");
        }
    }
}