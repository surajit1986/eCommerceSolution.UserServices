
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace eCommerce.UserServices.Infrastruture.Context;

public class DapperDbContext 
{
    private readonly IConfiguration _config;
    private readonly IDbConnection _dbConn;
    public DapperDbContext(IConfiguration config)
    {
        _config = config;
        var connStr = _config.GetConnectionString("PostgresConnection");
        _dbConn = new NpgsqlConnection(connStr);
        
    }

    public IDbConnection NpgDbConnection => _dbConn;

}
