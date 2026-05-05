using cs_record_shop.DataModels;

namespace cs_record_shop.Repositories
{
    public interface IAlbumRepository
    {
        public List<Album> FindAllAlbums();
    }

    public class AlbumRepository : IAlbumRepository
    {


    }
}
