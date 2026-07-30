using System.ComponentModel.DataAnnotations;

namespace Comentapp.AuthenticationManager.Endpoint.DTOs
{
    /// <summary>
    /// Actualización parcial de la cuenta. Solo los campos presentes cambian.
    /// Un string vacío en ProfilePhotoUrl borra la foto.
    /// </summary>
    public class UpdateAccountRequest
    {
        [StringLength(50, MinimumLength = 3)]
        public string? UserName { get; set; }

        [StringLength(300)]
        public string? ProfilePhotoUrl { get; set; }
    }
}
