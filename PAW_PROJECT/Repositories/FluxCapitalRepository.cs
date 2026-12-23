using Microsoft.EntityFrameworkCore;
using PAW_PROJECT.Data;
using PAW_PROJECT.Models;

namespace PAW_PROJECT.Repositories
{
    public class FluxCapitalRepository : IFluxCapitalRepository
    {
        private readonly ApplicationDbContext _context;

        public FluxCapitalRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FluxCapital>> GetAllAsync() =>
            await _context.FluxuriCapitale.Include(f => f.Ecosistem).ToListAsync();

        public async Task<FluxCapital?> GetByIdAsync(int id) =>
            await _context.FluxuriCapitale.FirstOrDefaultAsync(f => f.Id == id);

        public async Task AddAsync(FluxCapital flux)
        {
            _context.FluxuriCapitale.Add(flux);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(FluxCapital flux)
        {
            var existent = await _context.FluxuriCapitale.FirstOrDefaultAsync(f => f.Id == flux.Id);
            if (existent == null) return;

            existent.SumaRON = flux.SumaRON;
            existent.Vector = flux.Vector;
            existent.DataTimp = flux.DataTimp;
            existent.EcosistemId = flux.EcosistemId;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var flux = await _context.FluxuriCapitale.FirstOrDefaultAsync(f => f.Id == id);
            if (flux != null)
            {
                _context.FluxuriCapitale.Remove(flux);
                await _context.SaveChangesAsync();
            }
        }
    }
}