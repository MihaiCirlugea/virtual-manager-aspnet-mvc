using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PAW_PROJECT.Data;
using PAW_PROJECT.Models;
using PAW_PROJECT.Repositories;
using Xunit;

namespace PAW_PROJECT.Tests
{
    // Verifică regula principală: un utilizator nu vede și nu modifică datele altuia
    public class DataIsolationTests : IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        public DataIsolationTests()
        {
            _connection.Open();
            using var db = ContextFor(null);
            db.Database.Migrate();
            db.Users.AddRange(new ApplicationUser { Id = "ana" }, new ApplicationUser { Id = "bogdan" });
            db.SaveChanges();
        }

        public void Dispose() => _connection.Dispose();

        private ApplicationDbContext ContextFor(string? userId)
        {
            var http = new DefaultHttpContext();
            if (userId != null)
                http.User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId) }, "Test"));

            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options;
            return new ApplicationDbContext(options, new HttpContextAccessor { HttpContext = http });
        }

        private async Task<(int EcosistemId, int ActivitateId)> SeedForAna()
        {
            using var db = ContextFor("ana");
            var ecosistem = new Ecosistem { Denumire = "Facultate" };
            await new EcosistemRepository(db).AddAsync(ecosistem);
            var activitate = new Activitate { Denumire = "Proiect", EfortOre = 2, EcosistemId = ecosistem.Id };
            await new ActivitateRepository(db).AddAsync(activitate);
            return (ecosistem.Id, activitate.Id);
        }

        [Fact]
        public async Task Users_see_only_their_own_data()
        {
            var (ecosistemId, _) = await SeedForAna();

            using var ana = ContextFor("ana");
            Assert.Single(await new EcosistemRepository(ana).GetAllAsync());
            Assert.Single(await new ActivitateRepository(ana).GetAllAsync());

            using var bogdan = ContextFor("bogdan");
            Assert.Empty(await new EcosistemRepository(bogdan).GetAllAsync());
            Assert.Empty(await new ActivitateRepository(bogdan).GetAllAsync());
            Assert.Null(await new EcosistemRepository(bogdan).GetByIdAsync(ecosistemId));
        }

        [Fact]
        public async Task Users_cannot_change_or_delete_data_of_others()
        {
            var (ecosistemId, activitateId) = await SeedForAna();

            using (var bogdan = ContextFor("bogdan"))
            {
                await new EcosistemRepository(bogdan).UpdateAsync(new Ecosistem { Id = ecosistemId, Denumire = "Furat" });
                await new EcosistemRepository(bogdan).DeleteAsync(ecosistemId);
                await new ActivitateRepository(bogdan).DeleteAsync(activitateId);
            }

            using var ana = ContextFor("ana");
            Assert.Equal("Facultate", (await new EcosistemRepository(ana).GetByIdAsync(ecosistemId))?.Denumire);
            Assert.NotNull(await new ActivitateRepository(ana).GetByIdAsync(activitateId));
        }

        [Fact]
        public async Task Editing_an_activity_keeps_its_creation_date()
        {
            var (ecosistemId, activitateId) = await SeedForAna();
            DateTime created;
            using (var db = ContextFor("ana"))
                created = (await new ActivitateRepository(db).GetByIdAsync(activitateId))!.DataInregistrare;

            using (var db = ContextFor("ana"))
                await new ActivitateRepository(db).UpdateAsync(new Activitate
                {
                    Id = activitateId, Denumire = "Proiect final", EfortOre = 3, Status = 2, EcosistemId = ecosistemId,
                    DataInregistrare = DateTime.Now.AddDays(5)
                });

            using var check = ContextFor("ana");
            var activitate = (await new ActivitateRepository(check).GetByIdAsync(activitateId))!;
            Assert.Equal(created, activitate.DataInregistrare);
            Assert.Equal(2, activitate.Status);
        }
    }
}
