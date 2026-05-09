using Microsoft.AspNetCore.Mvc;

namespace Modul10_103022400007.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private static List<Game> _game = new List<Game>
        {
            new Game { Id = 1, Nama = "Valorant", Developer = "Riot Games", TahunRilis = 2020, Genre = "FPS", Rating = 8.5, Platform = ["PC"], Mode = ["Multiplayer"], IsOnline = true, Harga = 0},
            new Game { Id = 2, Nama = "GTA V", Developer = "Rockstar Games", TahunRilis = 2013, Genre = "Open World", Rating = 9.5, Platform =  ["PC", "PS4", "PS5", "Xbox"], Mode = ["Singleplayer", "Multiplayer"], IsOnline = true, Harga = 300000},
            new Game { Id = 3, Nama = "The Witcher 3", Developer = "CD Projekt Red", TahunRilis = 2015, Genre = "RPG", Rating = 9.7, Platform =  ["PC", "PS4", "PS5", "Xbox"], Mode = ["Singleplayer"], IsOnline = false, Harga = 250000},
        };

        [HttpGet]
        public IEnumerable<Game> GetAll() => _game;

        [HttpGet("{id}")]
        public ActionResult<Game> GetById(int id)
        {
            var game = _game.FirstOrDefault(g => g.Id == id);
            return (game == null) ? NotFound() : game;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Game newGame)
        {
            _game.Add(newGame);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult<Game> Update(int id, Game updateGame)
        {
            var index = _game.FindIndex(g => g.Id == id);
            if(index == -1)
            {
                return NotFound();
            }
            _game[index] = updateGame;
            return Ok(updateGame);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var game = _game.FirstOrDefault(f => f.Id == id);
            if (game != null) _game.Remove(game);
            return Ok();
        }
    }
}
