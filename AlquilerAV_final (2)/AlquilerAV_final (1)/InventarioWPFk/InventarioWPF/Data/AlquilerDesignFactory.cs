using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioWPF.Data
{
    public class AlquilerDesignFactory : IDesignTimeDbContextFactory<AlquilerDbContext>
    {
        public AlquilerDbContext CreateDbContext(string[] args)
        {
            var cs = @"Server=(localdb)\MSSQLLocalDB;Database=AlquilerAVDb;Trusted_Connection=True;TrustServerCertificate=True;";
            var options = new DbContextOptionsBuilder<AlquilerDbContext>()
                .UseSqlServer(cs).Options;
            return new AlquilerDbContext(options);
        }
    }
}
