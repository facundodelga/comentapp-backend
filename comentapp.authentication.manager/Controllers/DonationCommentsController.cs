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
    public class DonationCommentsController(IDonationCheckoutService checkoutService) : ControllerBase
    {
        /// <summary>
        /// Crea una intención de donación con comentario y devuelve la URL de checkout de Mercado Pago.
        /// El comentario queda sin confirmar hasta la verificación server-side del pago (webhook).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] DonationCommentRequest request)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
            {
                return Unauthorized();
            }

            var result = await checkoutService.CreateAsync(userId, request);
            if (!result.Success)
            {
                return result.Error switch
                {
                    DonationErrorCode.CreatorNotFound => NotFound(new { error = "El creador no existe." }),
                    DonationErrorCode.CreatorNotConnected => UnprocessableEntity(new { error = "El creador no puede recibir donaciones todavía." }),
                    DonationErrorCode.BelowMinimum => UnprocessableEntity(new { error = "El monto es menor al mínimo del creador." }),
                    DonationErrorCode.LinksNotAllowed => UnprocessableEntity(new { error = "El creador no permite links en el comentario." }),
                    _ => StatusCode(502, new { error = "No se pudo iniciar el pago con Mercado Pago." }),
                };
            }

            return Ok(result.Response);
        }
    }
}
