using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.DTO;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IGenresServices _genresservices;

        public GenresController(IGenresServices genresservices)
        {
            _genresservices = genresservices;
        }

        [HttpGet]
        public async Task<IActionResult> GetGenres()
        {
            var genres = await _genresservices.GetAllGenresAsync();
            return Ok(genres);
        }
        [HttpPost]
        public async Task<IActionResult> CreateGenre([FromBody] CreateGenreDTO dto)
        {
            var genre = new Genre { Name = dto.Name };
            await _genresservices.CreateGenreAsync(genre);
            return Ok(genre);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateGenre(int id, [FromBody] CreateGenreDTO dto)
        {
            var genre = await _genresservices.GetGenreByIdAsync(id);
            if (genre == null)   
                return NotFound($"no genre found with id :{id}");

            genre.Name = dto.Name;
            await _genresservices.UpdateGenreAsync(genre);
            return Ok(genre);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGenre(int id)
        {
            var genre = await _genresservices.GetGenreByIdAsync(id);
            if (genre == null)
                return NotFound($"no genre found with id :{id}");
            await _genresservices.DeleteGenreAsync(genre);
            return Ok(genre);
        }
    }
}
