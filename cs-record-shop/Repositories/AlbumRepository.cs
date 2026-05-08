using cs_record_shop.DataModels;
using Microsoft.Data.Sqlite;
using cs_record_shop.DBContexts;
using Microsoft.EntityFrameworkCore;

namespace cs_record_shop.Repositories
{


    public interface IAlbumRepository
    {
        public List<Album> FindAllAlbums();
        public Album AddNewAlbum(Album newAlbum);
        public Album FindAlbumById(int id);
    }

    public class AlbumRepository : IAlbumRepository
    {
        private static string connectionString = System.Configuration.ConfigurationManager.AppSettings["CONNECTION_STRING"];

        
        private readonly RecordStoreDbContext _dbContext;
        
        public AlbumRepository(RecordStoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public List<Album> FindAllAlbums()
        {
            return _dbContext.Albums.ToList();
        }
        public Album AddNewAlbum(Album newAlbum)
        {
            _dbContext.Albums.Add(newAlbum);
            _dbContext.SaveChanges();

            return newAlbum;

        }

        public Album FindAlbumById(int id)
        {
            return _dbContext.Albums.FirstOrDefault(a => a.Id == id);
        }
    }
}
