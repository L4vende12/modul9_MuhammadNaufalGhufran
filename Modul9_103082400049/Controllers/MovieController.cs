using Microsoft.AspNetCore.Mvc;
using Modul9_103082400049.Models;

namespace Modul9_103082400049.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private static List<Movie> movieList = new List<Movie>
        {
            new Movie("The Shawshank Redemption", "Frank Darabont",
                new List<string> { "Tim Robbins", "Morgan Freeman" },
                "Two imprisoned men bond over a number of years."),
            new Movie("The Godfather", "Francis Ford Coppola",
                new List<string> { "Marlon Brando", "Al Pacino" },
                "The aging patriarch of an organized crime dynasty transfers control to his reluctant son."),
            new Movie("The Dark Knight", "Christopher Nolan",
                new List<string> { "Christian Bale", "Heath Ledger" },
                "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham.")
        };

        // i. GET /api/Movies [cite: 83, 93]
        [HttpGet]
        public IEnumerable<Movie> Get()
        {
            return movieList;
        }

        // ii. GET /api/Movies/{id} [cite: 87, 95]
        [HttpGet("{id}")]
        public ActionResult<Movie> Get(int id)
        {
            if (id < 0 || id >= movieList.Count)
            {
                return NotFound();
            }
            return movieList[id];
        }

        [HttpPost]
        public void Post([FromBody] Movie value)
        {
            movieList.Add(value);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (id < 0 || id >= movieList.Count)
            {
                return NotFound();
            }
            movieList.RemoveAt(id);
            return Ok();
        }
    }
}