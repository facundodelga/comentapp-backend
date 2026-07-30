using Comentapp.AuthenticationManager.Endpoint.DTOs;
using comentapp.persistence.Models;
using comentapp.persistence.Repository;

namespace Comentapp.AuthenticationManager.Endpoint.Services
{
    public class CreatorPageConfigService(
        ICreatorRepository creatorRepository,
        ICreatorMercadoPagoAccountRepository accountRepository) : ICreatorPageConfigService
    {
        private const int MaxPresets = 6;

        public async Task<CreatorPageConfigResponse?> GetOwnerAsync(int userId)
        {
            var creator = await creatorRepository.GetByUserIdAsync(userId);
            if (creator is null)
            {
                return null;
            }

            var connected = await IsConnectedAsync(creator.Id);
            return ToOwnerResponse(creator, connected);
        }

        public async Task<PageConfigResult> UpdateAsync(int userId, UpdateCreatorPageConfigRequest request)
        {
            var creator = await creatorRepository.GetByUserIdAsync(userId);
            if (creator is null)
            {
                return Fail(PageConfigErrorCode.NotCreator);
            }

            // Validar URLs presentes.
            foreach (var url in new[] { request.CoverPhotoUrl, request.InstagramLink, request.TikTokLink,
                                        request.YouTubeLink, request.TwitchLink, request.KickLink })
            {
                if (url is not null && !UrlValidator.IsValidOrEmpty(url))
                {
                    return Fail(PageConfigErrorCode.InvalidUrl);
                }
            }

            // Minimum + presets efectivos tras el update.
            var effectiveMinimum = request.MinimumAmount ?? creator.MinimumAmount;
            if (effectiveMinimum is < 0)
            {
                return Fail(PageConfigErrorCode.InvalidAmounts);
            }

            var effectivePresets = request.PresetAmounts ?? creator.PresetAmounts;
            if (effectivePresets.Count > MaxPresets
                || effectivePresets.Any(p => p <= 0)
                || (effectiveMinimum is decimal min && effectivePresets.Any(p => p < min)))
            {
                return Fail(PageConfigErrorCode.InvalidAmounts);
            }

            // Aplicar cambios (solo campos presentes).
            if (request.Description is not null) creator.Description = Nullify(request.Description);
            if (request.CoverPhotoUrl is not null) creator.CoverPhotoUrl = Nullify(request.CoverPhotoUrl);
            if (request.MinimumAmount is not null) creator.MinimumAmount = request.MinimumAmount;
            if (request.PresetAmounts is not null) creator.PresetAmounts = request.PresetAmounts;
            if (request.AllowLinks is not null) creator.AllowLinks = request.AllowLinks.Value;
            if (request.InstagramLink is not null) creator.InstagramLink = Nullify(request.InstagramLink);
            if (request.TikTokLink is not null) creator.TikTokLink = Nullify(request.TikTokLink);
            if (request.YouTubeLink is not null) creator.YouTubeLink = Nullify(request.YouTubeLink);
            if (request.TwitchLink is not null) creator.TwitchLink = Nullify(request.TwitchLink);
            if (request.KickLink is not null) creator.KickLink = Nullify(request.KickLink);

            creatorRepository.Update(creator);
            await creatorRepository.SaveChangesAsync();

            var connected = await IsConnectedAsync(creator.Id);
            return new PageConfigResult { Success = true, Response = ToOwnerResponse(creator, connected) };
        }

        public async Task<PublicCreatorPageResponse?> GetPublicAsync(string creatorName)
        {
            var creator = await creatorRepository.GetByCreatorNameAsync(creatorName);
            if (creator is null)
            {
                return null;
            }

            var connected = await IsConnectedAsync(creator.Id);
            return new PublicCreatorPageResponse
            {
                CreatorName = creator.CreatorName,
                Description = creator.Description,
                CoverPhotoUrl = creator.CoverPhotoUrl,
                MinimumAmount = creator.MinimumAmount,
                PresetAmounts = creator.PresetAmounts,
                AllowLinks = creator.AllowLinks,
                InstagramLink = creator.InstagramLink,
                TikTokLink = creator.TikTokLink,
                YouTubeLink = creator.YouTubeLink,
                TwitchLink = creator.TwitchLink,
                KickLink = creator.KickLink,
                CanReceiveDonations = connected,
            };
        }

        private async Task<bool> IsConnectedAsync(int creatorId)
        {
            var account = await accountRepository.GetByCreatorIdAsync(creatorId);
            return account?.IsConnected ?? false;
        }

        private static CreatorPageConfigResponse ToOwnerResponse(Creator creator, bool connected) => new()
        {
            CreatorName = creator.CreatorName,
            Description = creator.Description,
            CoverPhotoUrl = creator.CoverPhotoUrl,
            MinimumAmount = creator.MinimumAmount,
            PresetAmounts = creator.PresetAmounts,
            AllowLinks = creator.AllowLinks,
            InstagramLink = creator.InstagramLink,
            TikTokLink = creator.TikTokLink,
            YouTubeLink = creator.YouTubeLink,
            TwitchLink = creator.TwitchLink,
            KickLink = creator.KickLink,
            MercadoPagoConnected = connected,
        };

        private static string? Nullify(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static PageConfigResult Fail(PageConfigErrorCode error) =>
            new() { Success = false, Error = error };
    }
}
