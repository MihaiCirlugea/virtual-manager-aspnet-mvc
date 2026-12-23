using Microsoft.EntityFrameworkCore;
using PAW_PROJECT.Data;
using PAW_PROJECT.Models;

namespace PAW_PROJECT.Repositories
{
    public class EcosistemRepository : IEcosistemRepository
    {
        private readonly ApplicationDbContext _context;

        public EcosistemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ecosistem>> GetAllAsync() => await _context.Ecosisteme.ToListAsync();

        public async Task<Ecosistem?> GetByIdAsync(int id)
        {
            // Folosim Include pentru a încărca datele din tabelele legate
            return await _context.Ecosisteme
                .Include(e => e.Activitati)
                .Include(e => e.Fluxuri) 
                .FirstOrDefaultAsync(m => m.Id == id);
        }
        public async Task AddAsync(Ecosistem ecosistem)
        {
            ecosistem.UserId = _context.CurrentUserId;
            _context.Ecosisteme.Add(ecosistem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Ecosistem ecosistem)
        {
            // Căutarea trece prin filtrul pe utilizator, deci nu se poate modifica ecosistemul altcuiva
            var existent = await _context.Ecosisteme.FirstOrDefaultAsync(e => e.Id == ecosistem.Id);
            if (existent == null) return;

            existent.Denumire = ecosistem.Denumire;
            existent.ObiectivMacro = ecosistem.ObiectivMacro;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ecosistem = await _context.Ecosisteme.FirstOrDefaultAsync(e => e.Id == id);
            if (ecosistem != null)
            {
                _context.Ecosisteme.Remove(ecosistem);
                await _context.SaveChangesAsync();
            }
        }
    }
}