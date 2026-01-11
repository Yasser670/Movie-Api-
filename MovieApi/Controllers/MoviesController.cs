using AutoMapper;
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
    public class MoviesController : ControllerBase
    {
        private readonly IMoviesServices _moviesservices;
        private readonly IMapper _mapper;


        public MoviesController(IMoviesServices moviesservices, IMapper mapper)
        {
            _moviesservices = moviesservices;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _moviesservices.GetAllMoviesAsync();
            var moviesDto = _mapper.Map<IEnumerable<MovieDTO>>(movies);
            return Ok(moviesDto);
            //return Ok(movies);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _moviesservices.GetMovieByIdAsync(id);
            if (movie == null)
                return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovie([FromForm] MovieDTO dto)
        {
            if (dto.Poster == null)
                return BadRequest("Poster is required.");
            var movie =_mapper.Map<Movie>(dto);
            //var movie = new Movie
            //{
            //    Title = dto.Title,
            //    Year = dto.Year,
            //    Rate = dto.Rate,
            //    Storyline = dto.Storyline,
            //    Poster = dataStream.ToArray(),
            //    GenreId = dto.GenreId
            //};
            using var dataStream = new MemoryStream();
            await dto.Poster.CopyToAsync(dataStream);
            movie.Poster = dataStream.ToArray();
            await _moviesservices.CreateMovieAsync(movie);
            return Ok(movie);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMovie(int id, [FromForm] MovieDTO dto)
        {
            var movie = await _moviesservices.GetMovieByIdAsync(id);
            if (movie == null)
                return NotFound();
            
            _mapper.Map(dto, movie);

            if (dto.Poster != null)
            {
                using var dataStream = new MemoryStream();
                await dto.Poster.CopyToAsync(dataStream);
                movie.Poster = dataStream.ToArray();
            }
            //using var dataStream = new MemoryStream();
            //await dto.Poster.CopyToAsync(dataStream);

            //movie.Title = dto.Title;
            //movie.Year = dto.Year;
            //movie.Rate = dto.Rate;
            //movie.Storyline = dto.Storyline;
            //movie.Poster = dataStream.ToArray();
            //movie.GenreId = dto.GenreId;

            await _moviesservices.UpdateMovieAsync(movie);
            return Ok(movie);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _moviesservices.GetMovieByIdAsync(id);
            if (movie == null)
                return NotFound();
            await _moviesservices.DeleteMovieAsync(movie);
            return NoContent();
        }
    }
}
