namespace eCommerce.UserServices.Core.DTO;

public record AuthenticationResponse
(
    Guid UserId,
    string? UserName,
    string? Email,
    string? Gender,
    string? Token,
    bool IsSuccess
 )
{
    public AuthenticationResponse() : this(default, default, default, default, default,default)
    {

    }
}

