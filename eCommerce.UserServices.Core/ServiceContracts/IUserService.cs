using eCommerce.UserServices.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.UserServices.Core.ServiceContracts;

public interface IUserService
{
    Task<AuthenticationResponse?> LoginAsync(LoginRequest login);
    Task<AuthenticationResponse?> RegistrationAsync(RegistrationRequest registrationRequest);

}
