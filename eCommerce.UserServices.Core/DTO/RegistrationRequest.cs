using eCommerce.UserServices.Core.Helper;

namespace eCommerce.UserServices.Core.DTO;

public record RegistrationRequest(string? UserName, string? Email, string? Password, GenderOptions Gender);

