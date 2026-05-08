using cs_record_shop.DataModels;
using Microsoft.EntityFrameworkCore;

namespace cs_record_shop.DBContexts
{


    public class RecordStoreDbContext : DbContext
    {
        private readonly string _filePath = (".\\Resources\\Albums.json");

        public DbSet<Album> Albums { get; set; }

        public RecordStoreDbContext(DbContextOptions<RecordStoreDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") is "Development")
            {
                base.OnModelCreating(modelBuilder);
                var albums = Utils.GetFileContent<Album>(_filePath);

                modelBuilder.Entity<Album>().HasData(albums);
            }
        }
    }
}
