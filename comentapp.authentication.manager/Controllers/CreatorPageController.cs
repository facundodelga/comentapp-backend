using System.Security.Claims;
using Comentapp.AuthenticationManager.Endpoint.DTOs;
using Comentapp.AuthenticationManager.Endpoint.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Comentapp.AuthenticationManager.Endpoint.Controllers
{
    /// <summary>
    /// Config de la página de donaciones del creador (paso 3): edición del dueño y lectura pública.
    /// </summary>
    [Route("Creators")]
    [ApiController]
    public class CreatorPageController(ICreatorPageConfigService pageConfigService) : ControllerBase
    {
        /// <summary>Config editable del creador autenticado.</summary>
        [Authorize]
        [HttpGet("me/page-config")]
        public async Task<IActionResult> GetOwnerConfig()
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var config = await pageConfigService.GetOwnerAsync(userId);
            return config is null ? NotFound() : Ok(config);
        }

        /// <summary>Actualiza la config de la página del creador autenticado.</summary>
        [Authorize]
        [HttpPatch("me/page-config")]
        public async Task<IActionResult> UpdateOwnerConfig([FromBody] UpdateCreatorPageConfigRequest request)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await pageConfigService.UpdateAsync(userId, request);
            if (!result.Success)
            {
                return result.Error switch
                {
                    PageConfigErrorCode.NotCreator => NotFound(),
                    PageConfigErrorCode.InvalidUrl => BadRequest(new { error = "Una de las URLs no es válida." }),
                    PageConfigErrorCode.InvalidAmounts => BadRequest(new { error = "Montos inválidos (mínimo/presets)." }),
                    _ => BadRequest(),
                };
            }

            return Ok(result.Response);
        }

        /// <summary>Datos públicos de la página de donaciones, para render del frontend.</summary>
        [AllowAnonymous]
        [HttpGet("{creatorName}/page")]
        public async Task<IActionResult> GetPublicPage(string creatorName)
        {
            var page = await pageConfigService.GetPublicAsync(creatorName);
            return page is null ? NotFound() : Ok(page);
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId);
        }
    }
}
