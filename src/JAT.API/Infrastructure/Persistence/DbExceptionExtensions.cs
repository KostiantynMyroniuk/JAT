using Microsoft.Data.SqlClient;

namespace JAT.API.Infrastructure.Persistence
{
    public static class DbExceptionExtensions
    {
        public static bool IsUniqueViolation(this Exception exception)
        {
            return exception is SqlException { Number: 2627 or 2601 } ? true : false;
        }
    }
}
