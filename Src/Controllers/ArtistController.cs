using APISpotify.Src.Commands;
using APISpotify.Src.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace APISpotify.Src.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ArtistController : ControllerBase
    {
        private readonly IGetArtist _getArtist;

        public ArtistController(IGetArtist getArtist)
        {
            _getArtist = getArtist;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ArtistResponse>> GetArtistAsync(string id)
        {
            return await _getArtist.Execute(id);
            
        }
    }
}