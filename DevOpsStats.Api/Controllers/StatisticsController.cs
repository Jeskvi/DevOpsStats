using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Dapper;
using DevOpsStats.Api.Models;

namespace DevOpsStats.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IConfiguration _config;

        public StatisticsController(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// provides project statistics ordered by timestamp ascending
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<ProjectStat>> Get()
        {
            var connString = _config.GetConnectionString("StatsDb");

            using var conn = new SqlConnection(connString);

            // Get statistics ordered by Timestamp ascending
            var sql = "SELECT * FROM ProjectStats ORDER BY Timestamp ASC";

            var stats = await conn.QueryAsync<ProjectStat>(sql);

            return stats;
        }
    }
}
