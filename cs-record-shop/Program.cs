
using cs_record_shop.DBContexts;
using cs_record_shop.Repositories;
using cs_record_shop.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace cs_record_shop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string connectionString = System.Configuration.ConfigurationManager.AppSettings["CONNECTION_STRING"];

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddScoped<IAlbumService, AlbumService>();
            builder.Services.AddScoped<IAlbumRepository, AlbumRepository>();

            if (builder.Environment.IsDevelopment())
            {
                var sqliteConnection = new SqliteConnection(connectionString);
                sqliteConnection.Open();

                builder.Services.AddDbContext<RecordStoreDbContext>(options =>
                {
                    options.UseSqlite(sqliteConnection);
                });
            }
            else
            {
                builder.Services.AddDbContext<RecordStoreDbContext>(options =>
                {
                    options.UseSqlServer(connectionString); // Change connection string to SQLEXPRESS server
                });

            }

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<RecordStoreDbContext>();
                db.Database.EnsureCreated();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
