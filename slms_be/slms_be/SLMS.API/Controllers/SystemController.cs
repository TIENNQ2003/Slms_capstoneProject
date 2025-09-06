using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SLMS.Data.DBContext;
using System;
using System.Data;
using System.Threading.Tasks;

namespace SLMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private readonly SLMSDBContext _dbContext;

        public SystemController(SLMSDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Trả về thông tin dung lượng cơ sở dữ liệu: đang sử dụng, đã cấp phát, tối đa và phần trăm sử dụng.
        /// </summary>
        [HttpGet("db-used-space")]
        public async Task<IActionResult> GetDatabaseUsedSpace()
        {
            var conn = _dbContext.Database.GetDbConnection();

            await using var command = conn.CreateCommand();
            command.CommandText = @"
                SELECT
                    SUM(FILEPROPERTY(name, 'SpaceUsed')) * 8.0 / 1024 AS UsedSpaceMB,
                    SUM(size) * 8.0 / 1024 AS AllocatedSizeMB,
                    SUM(CASE 
                            WHEN max_size = -1 THEN size * 8.0 / 1024
                            ELSE max_size * 8.0 / 1024 
                        END) AS MaxSizeMB
                FROM sys.database_files
                WHERE type_desc IN ('ROWS', 'LOG')
                  AND DB_NAME() = DB_NAME()";

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                double usedMB = reader["UsedSpaceMB"] != DBNull.Value ? Convert.ToDouble(reader["UsedSpaceMB"]) : 0;
                double allocatedMB = reader["AllocatedSizeMB"] != DBNull.Value ? Convert.ToDouble(reader["AllocatedSizeMB"]) : 0;
                double maxMB = reader["MaxSizeMB"] != DBNull.Value ? Convert.ToDouble(reader["MaxSizeMB"]) : 0;

                // Chuyển sang GB
                double usedGB = usedMB / 1024;
                double allocatedGB = allocatedMB / 1024;
                double maxGB = maxMB / 1024;

                // Tính phần trăm sử dụng
                double allocatedUsagePercent = allocatedGB > 0
                    ? Math.Round((usedGB / allocatedGB) * 100, 2)
                    : 0;

                double maxUsagePercent = maxGB > 0
                    ? Math.Round((usedGB / maxGB) * 100, 2)
                    : 0;

                return Ok(new
                {
                    UsedSpaceGB = Math.Round(usedGB, 2),
                    AllocatedSizeGB = Math.Round(allocatedGB, 2),
                    MaxSizeGB = Math.Round(maxGB, 2),
                    AllocatedUsagePercent = allocatedUsagePercent,
                    MaxUsagePercent = maxUsagePercent
                });
            }

            return Ok(new
            {
                UsedSpaceGB = 0.0,
                AllocatedSizeGB = 0.0,
                MaxSizeGB = 0.0,
                AllocatedUsagePercent = 0.0,
                MaxUsagePercent = 0.0
            });
        }
    }
}
