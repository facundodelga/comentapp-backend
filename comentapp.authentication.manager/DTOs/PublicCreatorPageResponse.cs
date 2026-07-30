namespace Comentapp.AuthenticationManager.Endpoint.DTOs
{
    /// <summary>Datos públicos para renderizar la página de donaciones (sin secretos).</summary>
    public class PublicCreatorPageResponse
    {
        public required string CreatorName { get; init; }
        public string? Description { get; init; }
        public string? CoverPhotoUrl { get; init; }
        public decimal? MinimumAmount { get; init; }
        public required List<decimal> PresetAmounts { get; init; }
        public required bool AllowLinks { get; init; }
        public string? InstagramLink { get; init; }
        public string? TikTokLink { get; init; }
        public string? YouTubeLink { get; init; }
        public string? TwitchLink { get; init; }
        public string? KickLink { get; init; }
        public required bool CanReceiveDonations { get; init; }
    }
}
