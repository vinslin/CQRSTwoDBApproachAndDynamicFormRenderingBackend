using Microsoft.Data.SqlClient;
using System.Data;


namespace CQRSTwoDBApproachAndDynamicFormRenderingBackend.Data
{
    public class DynamicFormsReadDapperContext
    {
        private readonly IConfiguration _configuration;

        public DynamicFormsReadDapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection CreateReadConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("ReadDB"));
        }
    }
}
