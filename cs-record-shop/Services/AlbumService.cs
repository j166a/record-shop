using cs_record_shop.DataModels;

namespace cs_record_shop.Services
{
    public interface IAlbumsService
    {
        public List<Album> FetchAllAlbums();
    }
    public class AlbumService : IAlbumsService
    {
        private readonly IAlbumsService _albumRepository;

        public AlbumService(IAlbumsService albumRepository)
        {
            _albumRepository = albumRepository;
        }

        public List<Album> FetchAllAlbums()
        {
            return _albumRepository.FindAllAlbums();
        }
    }
}
