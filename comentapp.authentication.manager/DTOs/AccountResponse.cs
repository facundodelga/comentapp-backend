namespace Comentapp.AuthenticationManager.Endpoint.DTOs
{
    public class AccountResponse
    {
        public required string? Name { get; init; }
        public required string? Surname { get; init; }
        public required string? UserName { get; init; }
        public required string Email { get; init; }
        public required string? ProfilePhotoUrl { get; init; }
        public required bool IsCreator { get; init; }
    }
}
