using System.Security.Claims;
using Comentapp.AuthenticationManager.Endpoint.DTOs;
using Comentapp.AuthenticationManager.Endpoint.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Comentapp.AuthenticationManager.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController(IAccountService accountService) : ControllerBase
    {
        /// <summary>Configuración de cuenta del usuario autenticado.</summary>
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var response = await accountService.GetAsync(userId);
            return response is null ? NotFound() : Ok(response);
        }

        /// <summary>Actualización parcial de la cuenta (username, foto de perfil).</summary>
        [HttpPatch("me")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateAccountRequest request)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await accountService.UpdateAsync(userId, request);
            if (!result.Success)
            {
                return result.Error switch
                {
                    AccountErrorCode.UserNotFound => NotFound(),
                    AccountErrorCode.UserNameTaken => Conflict(new { error = "El nombre de usuario ya está en uso." }),
                    AccountErrorCode.InvalidPhotoUrl => BadRequest(new { error = "La URL de la foto no es válida." }),
                    _ => BadRequest(),
                };
            }

            return Ok(result.Response);
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId);
        }
    }
}
