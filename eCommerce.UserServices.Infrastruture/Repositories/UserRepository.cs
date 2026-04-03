using Dapper;
using eCommerce.UserServices.Core.Entities;
using eCommerce.UserServices.Core.Helper;
using eCommerce.UserServices.Core.RepositoryContracts;
using eCommerce.UserServices.Infrastruture.Context;

namespace eCommerce.UserServices.Infrastruture.Repositories
{
    public class UserRepository : IUserRepository
    {
        private DapperDbContext _context;
        public UserRepository(DapperDbContext context)
        {
            _context = context;
        }
        public async Task<ApplicationUser?> AdduserAsync(ApplicationUser user)
        {
            user.UserId = Guid.NewGuid();

            string InsertQry = "INSERT INTO public.\"Users\" (\"UserId\", \"Email\", \"UserName\", \"Gender\", \"Password\") VALUES(@UserId, @Email, @UserName, @Gender, @Password)";
            var rows  = await _context.NpgDbConnection.ExecuteAsync(InsertQry, user);

            if (rows > 0)
                return user;
            else
                return null;
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email, string password)
        {
            string GetQuery = "SELECT * FROM PUBLIC.\"Users\" WHERE \"Email\"=@Email AND \"Password\"=@Password";
            var qryParam = new {Email  = email, Password = password};

            ApplicationUser? user = await _context.NpgDbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(GetQuery, qryParam);

            return user;
        }
    }
}
