using Comentapp.AuthenticationManager.Endpoint.DTOs;

namespace Comentapp.AuthenticationManager.Endpoint.Services
{
    public enum AccountErrorCode
    {
        None = 0,
        UserNotFound,
        UserNameTaken,
        InvalidPhotoUrl,
    }

    public class AccountResult
    {
        public required bool Success { get; init; }
        public AccountResponse? Response { get; init; }
        public AccountErrorCode Error { get; init; }
    }

    public interface IAccountService
    {
        Task<AccountResponse?> GetAsync(int userId);
        Task<AccountResult> UpdateAsync(int userId, UpdateAccountRequest request);
    }
}
