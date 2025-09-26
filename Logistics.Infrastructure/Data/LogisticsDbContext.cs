using Microsoft.EntityFrameworkCore;
using Logistics.Domain.Entities;
using System.Collections.Generic;

namespace Logistics.Infrastructure.Data
{
    public class LogisticsDbContext : DbContext
    {
        public LogisticsDbContext(DbContextOptions<LogisticsDbContext> options)
        : base(options) { }

        public DbSet<Transporter> Transporters { get; set; }
    }
}