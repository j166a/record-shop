using cs_record_shop.DataModels;
using cs_record_shop.Services;
using Microsoft.AspNetCore.Mvc;

namespace cs_record_shop.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlbumsController : ControllerBase
    {
        private readonly IAlbumService _albumService;

        public AlbumsController(IAlbumService albumService)
        {
            _albumService = albumService;
        }

        [HttpGet]
        public IActionResult GetAllAlbums()
        {
            var albums = _albumService.FetchAllAlbums();
            return Ok(albums); 
        }

        [HttpPost]
        public IActionResult PostNewAlbum(Album newAlbum)
        {
            var albums = _albumService.AddAnotherAlbum(newAlbum);
            return Created("/albums", albums); 
        }

        [HttpGet("{id}")]
        public IActionResult GetAlbumById(int id)
        {
            var album = _albumService.FetchAlbumById(id);
            return Ok(album);
        }
    }
}
