using Microsoft.EntityFrameworkCore;
using MvcParcialAWSJor.Models;

namespace MvcParcialAWSJor.Data
{
    public class ZapatillasDbContext : DbContext
    {
        public ZapatillasDbContext(DbContextOptions<ZapatillasDbContext> options) : base(options) {}
        public DbSet<Zapatilla> Zapatillas { get; set; }
    }
}
