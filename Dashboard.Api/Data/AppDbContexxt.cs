using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Dashboard.Model;

namespace Dashboard.Api.Data
{
    public class DashboardApiContext : DbContext
    {
        public DashboardApiContext(DbContextOptions<DashboardApiContext> options)
            : base(options)
        {
        }
        public DbSet<Admin> Admins { get; set; } = default!;
        public DbSet<Borrow> Borrowers { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<InventoryItem> InventoryItems { get; set; } = default!;
    }
}