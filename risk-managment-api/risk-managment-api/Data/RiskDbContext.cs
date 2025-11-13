using Microsoft.EntityFrameworkCore;

namespace risk_managment_api.Data
{
    public class RiskDbContext : DbContext
    {
        public RiskDbContext(DbContextOptions<RiskDbContext> options) : base(options)
        {
        }
    }
}
