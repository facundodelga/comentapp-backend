using Comentapp.AuthenticationManager.Endpoint.DTOs;
using comentapp.persistence.Models;
using comentapp.persistence.Repository;

namespace Comentapp.AuthenticationManager.Endpoint.Services
{
    public class AccountService(IUserRepository userRepository) : IAccountService
    {
        public async Task<AccountResponse?> GetAsync(int userId)
        {
            var user = await userRepository.GetByIdWithCreatorAsync(userId);
            return user is null ? null : ToResponse(user);
        }

        public async Task<AccountResult> UpdateAsync(int userId, UpdateAccountRequest request)
        {
            var user = await userRepository.GetByIdWithCreatorAsync(userId);
            if (user is null)
            {
                return Fail(AccountErrorCode.UserNotFound);
            }

            if (request.UserName is not null)
            {
                var newName = request.UserName.Trim();
                if (!string.Equals(newName, user.UserName, StringComparison.OrdinalIgnoreCase))
                {
                    if (await userRepository.UsernameExistsAsync(newName))
                    {
                        return Fail(AccountErrorCode.UserNameTaken);
                    }
                    user.UserName = newName;
                }
            }

            if (request.ProfilePhotoUrl is not null)
            {
                if (!UrlValidator.IsValidOrEmpty(request.ProfilePhotoUrl))
                {
                    return Fail(AccountErrorCode.InvalidPhotoUrl);
                }
                user.ProfilePhotoUrl = UrlValidator.IsClear(request.ProfilePhotoUrl)
                    ? null
                    : request.ProfilePhotoUrl.Trim();
            }

            user.UpdatedAt = DateTime.UtcNow;
            await userRepository.UpdateUserAsync(user);
            await userRepository.SaveChangesAsync();

            return new AccountResult { Success = true, Response = ToResponse(user) };
        }

        private static AccountResponse ToResponse(User user) => new()
        {
            Name = user.Name,
            Surname = user.Surname,
            UserName = user.UserName,
            Email = user.Email,
            ProfilePhotoUrl = user.ProfilePhotoUrl,
            IsCreator = user.Creator is not null,
        };

        private static AccountResult Fail(AccountErrorCode error) =>
            new() { Success = false, Error = error };
    }
}
