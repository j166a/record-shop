using cs_record_shop.DataModels;
using Microsoft.EntityFrameworkCore;

namespace cs_record_shop.Databases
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
                //albums.ForEach(a => Console.WriteLine(a.Title));

                modelBuilder.Entity<Album>().HasData(albums);
            }
        }
    }
}
