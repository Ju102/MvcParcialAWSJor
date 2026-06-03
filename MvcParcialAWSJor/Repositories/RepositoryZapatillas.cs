using Microsoft.EntityFrameworkCore;
using MvcParcialAWSJor.Data;
using MvcParcialAWSJor.Models;

namespace MvcParcialAWSJor.Repositories
{
    public class RepositoryZapatillas
    {
        private readonly ZapatillasDbContext context;

        public RepositoryZapatillas(ZapatillasDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            return await this.context.Zapatillas.ToListAsync();
        }

        public async Task CreateZapatilla(Zapatilla zapatilla)
        {
            int maxId = await this.context.Zapatillas.MaxAsync(z => (int?)z.Id) ?? 0;

            zapatilla.Id = maxId + 1;
            await this.context.Zapatillas.AddAsync(zapatilla);
            await this.context.SaveChangesAsync();
        }
    }
}
