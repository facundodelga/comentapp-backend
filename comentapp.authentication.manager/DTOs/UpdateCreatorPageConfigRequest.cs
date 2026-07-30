using System.ComponentModel.DataAnnotations;

namespace Comentapp.AuthenticationManager.Endpoint.DTOs
{
    /// <summary>
    /// Actualización parcial de la config de página del creador. Solo los campos presentes cambian.
    /// String vacío en URLs borra el campo. PresetAmounts presente reemplaza la lista completa.
    /// </summary>
    public class UpdateCreatorPageConfigRequest
    {
        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(300)]
        public string? CoverPhotoUrl { get; set; }

        public decimal? MinimumAmount { get; set; }

        public List<decimal>? PresetAmounts { get; set; }

        public bool? AllowLinks { get; set; }

        [StringLength(300)]
        public string? InstagramLink { get; set; }
        [StringLength(300)]
        public string? TikTokLink { get; set; }
        [StringLength(300)]
        public string? YouTubeLink { get; set; }
        [StringLength(300)]
        public string? TwitchLink { get; set; }
        [StringLength(300)]
        public string? KickLink { get; set; }
    }
}
