using Dumitriu_Constantin_EB_lab4.Models;
using Microsoft.EntityFrameworkCore;

namespace Dumitriu_Constantin_EB_lab4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
