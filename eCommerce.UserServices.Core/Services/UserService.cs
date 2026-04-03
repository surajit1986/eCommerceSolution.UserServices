using AutoMapper;
using eCommerce.UserServices.Core.DTO;
using eCommerce.UserServices.Core.Entities;
using eCommerce.UserServices.Core.RepositoryContracts;
using eCommerce.UserServices.Core.ServiceContracts;

namespace eCommerce.UserServices.Core.Services
{
    internal class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repo, IMapper mapper)
        {
            _userRepo = repo;
            _mapper = mapper;
        }
        public async Task<AuthenticationResponse?> LoginAsync(LoginRequest login)
        {
            if (!string.IsNullOrEmpty(login.Email) && !string.IsNullOrEmpty(login.Password))
            {
                var appUser = await _userRepo.GetUserByEmailAsync(login.Email, login.Password);
                if (appUser == null)
                {
                    return null;
                }
               // return new AuthenticationResponse(appUser.UserId,appUser.UserName, appUser.Email,appUser.Gender, "token", IsSuccess: true);
                return _mapper.Map<AuthenticationResponse>(appUser) with { IsSuccess = true, Token ="token" };
            }
            else
                return null;
        }

        public async Task<AuthenticationResponse?> RegistrationAsync(RegistrationRequest registrationRequest)
        {
            if (!string.IsNullOrEmpty(registrationRequest.Email) && !string.IsNullOrEmpty(registrationRequest.Password))
            {
                var appUser = new ApplicationUser() 
                            { UserId = Guid.NewGuid(), 
                              UserName = registrationRequest.UserName,
                              Email = registrationRequest.Email,
                              Password = registrationRequest.Password,
                              Gender = registrationRequest.Gender.ToString(),
                
                             };
                var newUser = await _userRepo.AdduserAsync(appUser);
                if (newUser == null)
                {
                    return null;
                }
                //return new AuthenticationResponse(appUser.UserId, appUser.UserName, appUser.Email, appUser.Gender, "token", IsSuccess: true);
                return _mapper.Map<AuthenticationResponse>(appUser) with { IsSuccess = true, Token ="token" };
            }
            else
                return null;
        }
    }
}
