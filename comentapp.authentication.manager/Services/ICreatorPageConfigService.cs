using Comentapp.AuthenticationManager.Endpoint.DTOs;

namespace Comentapp.AuthenticationManager.Endpoint.Services
{
    public enum PageConfigErrorCode
    {
        None = 0,
        NotCreator,
        InvalidUrl,
        InvalidAmounts,
    }

    public class PageConfigResult
    {
        public required bool Success { get; init; }
        public CreatorPageConfigResponse? Response { get; init; }
        public PageConfigErrorCode Error { get; init; }
    }

    public interface ICreatorPageConfigService
    {
        /// <summary>Config editable del creador dueño (userId de sesión). Null si no es creador.</summary>
        Task<CreatorPageConfigResponse?> GetOwnerAsync(int userId);

        /// <summary>Actualiza la config del creador dueño.</summary>
        Task<PageConfigResult> UpdateAsync(int userId, UpdateCreatorPageConfigRequest request);

        /// <summary>Datos públicos para render por nombre de creador. Null si no existe.</summary>
        Task<PublicCreatorPageResponse?> GetPublicAsync(string creatorName);
    }
}
