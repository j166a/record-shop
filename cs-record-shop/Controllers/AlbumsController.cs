using cs_record_shop.Services;
using Microsoft.AspNetCore.Mvc;

namespace cs_record_shop.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlbumsController : ControllerBase
    {
        private readonly IAlbumsService _albumService;

        public AlbumsController(IAlbumsService albumService)
        {
            _albumService = albumService;
        }

        [HttpGet]
        public IActionResult GetAllAlbums()
        {
            var albums = _albumService.FetchAllAlbums();
            return Ok(albums); 
        }
    }
}
