using System.Data;

namespace Urbancode.Authentication.API.DBContexts
{
    public interface IAuthDBContext
    {
        IDbConnection Connection { get; }
    }
}