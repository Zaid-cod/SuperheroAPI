using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using superheroApi.Models;
using System.Security.Cryptography.X509Certificates;

namespace superheroApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        //helps us to not renew the list everytime

        private static List<SuperHero> superHeroes = new List<SuperHero>
        {
            new SuperHero { Id = 1,FirstName = "Peter", LastName = " Parker", Place  = "Brooklyn ", Name = "SpiderMen"},
             new SuperHero { Id = 2,FirstName = "Bruce", LastName = " Wayne", Place  = "Gotham ", Name = "Batman"}


        }
         ;
        [HttpGet]
        public async Task<ActionResult<List<SuperHero>>> GetSuperHeros()
        {

            return Ok(superHeroes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SuperHero>> GetSuperHeroById(int id)
        {
            SuperHero? superHero = superHeroes.Find(x => x.Id == id);
            if (superHero == null)
                return NotFound("By id not found");

            return Ok(superHero);
        }
        [HttpPost]
        public async Task<ActionResult<List<SuperHero>>> AddSuperHero(SuperHero hero)
        {
            superHeroes.Add(hero);

            return Ok(superHeroes);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<List<SuperHero>>> UpdateSuperHero(int id, SuperHero hero)
        {
            SuperHero? superHero = superHeroes.Find(x => x.Id == id);
            if (superHero == null)
                return NotFound("SuperHero from this id not found");

            superHero.Name = hero.Name;
            superHero.FirstName = hero.FirstName;
            superHero.LastName = hero.LastName;
            superHero.Place = hero.Place;

            return Ok(superHeroes);



        }
        [HttpPut("{id}")]
        public ActionResult<List<SuperHero>> UpsertSuperHero(int id, SuperHero hero)
        {
            // 1. Try to find the existing hero
            SuperHero? existingHero = superHeroes.Find(x => x.Id == id);

            if (existingHero == null)
            {
                // 2. INSERT (The "Add" functionality)
                // It wasn't found, so we add it to the list.
                // We force the new hero's ID to match the URL ID for consistency.
                hero.Id = id;
                superHeroes.Add(hero);
            }
            else
            {
                // 3. UPDATE (The "Replace" functionality)
                // It was found, so we overwrite the properties.
                existingHero.Name = hero.Name;
                existingHero.FirstName = hero.FirstName;
                existingHero.LastName = hero.LastName;
                existingHero.Place = hero.Place;
            }

            // Return the updated database
            return Ok(superHeroes);
        }


    }
}
