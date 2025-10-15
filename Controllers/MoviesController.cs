using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using moviesapi_pj.Models;
using Microsoft.EntityFrameworkCore;

namespace moviesapi_pj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {        
        private readonly MovieContext _dbContext;        
        public MoviesController(MovieContext dbContext)
        {
            _dbContext = dbContext;
        }
        //GET api/Movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
        {
            if (_dbContext.Movies == null)
            {
                return NotFound();
            }
            return await _dbContext.Movies.ToListAsync();

        }
        //GET api/Movies/Id
        [HttpGet("{Id}")]
        public async Task<ActionResult<Movie>> GetMovies(int Id)
        {
            if (_dbContext.Movies == null)
            {
                return NotFound();
            }
            var movie = await _dbContext.Movies.FindAsync(Id);
            if (movie == null)
            {
                return NotFound();
            }
            return movie;
        }
        //adding record
        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(Movie movie)
        {
            _dbContext.Movies.Add(movie);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMovies), new { Id = movie.Id }, movie);
        }

        //PUT api/Movies/Id update a record
        [HttpPut("{Id}")]
        public async Task<IActionResult> PutMovie(int Id, Movie movie)
        {
            if (Id != movie.Id)
            {
                return BadRequest();
            }
            _dbContext.Entry(movie).State = EntityState.Modified;
            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        private bool MovieExists(long Id)
        {
            return (_dbContext.Movies?.Any(x => x.Id == Id)).GetValueOrDefault();
        }


        //DELETE api/Movies/Id
        [HttpDelete("{Id}")]
        public async Task<ActionResult<Movie>> DeleteMovie(int Id)
        {
            if (_dbContext.Movies == null)
            {
                return NotFound();
            }
            var movie = await _dbContext.Movies.FindAsync(Id);
            if (movie == null)
            {
                return NotFound();
            }

            _dbContext.Movies.Remove(movie);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

    }

}
