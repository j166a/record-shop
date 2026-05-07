using cs_record_shop.DataModels;
using cs_record_shop.Repositories;

namespace cs_record_shop.Services
{
    public interface IAlbumService
    {
        public List<Album> FetchAllAlbums();
        public Album AddAnotherAlbum(Album newAlbum);
        public Album FetchAlbumById(int id);

    }
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;

        public AlbumService(IAlbumRepository albumRepository)
        {
            _albumRepository = albumRepository;
        }

        public List<Album> FetchAllAlbums()
        {
            return _albumRepository.FindAllAlbums();
        }
        public Album AddAnotherAlbum(Album newAlbum)
        {
            return _albumRepository.AddNewAlbum(newAlbum);
        }

        public Album FetchAlbumById(int id)
        {
            return _albumRepository.FindAlbumById(id);
        }
    }
}
