using eCommerce.UserServices.Core.Entities;

namespace eCommerce.UserServices.Core.RepositoryContracts;

public interface IUserRepository
{
    Task<ApplicationUser?> AdduserAsync(ApplicationUser user);
    Task<ApplicationUser?> GetUserByEmailAsync(string email, string password);
}
