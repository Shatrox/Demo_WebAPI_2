using Demo_WebAPI_02.DTO;
using Demo_WebAPI_02.Models;
using Demo_WebAPI_02.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo_WebAPI_02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanetController : ControllerBase
    {
        private readonly PlanetRepository _planetRepository;


        public PlanetController(PlanetRepository planetRepository)
        {

            _planetRepository = planetRepository;
        }

        [HttpGet]

        public IActionResult GetAllPlanets()
        {

            IEnumerable<Planet> planets = _planetRepository.GetAll();
            {
                return Ok(planets.Select(p => new PlanetItemResponseDto { 
                
                
                    Id = p.Id,
                    Name = p.Name,
                
                
                
                }));


            }
        
        
        
        
        }

        [HttpGet("{id}")]

        public IActionResult GetPlanetsByID(int id) {
        
        
            Planet? planet = _planetRepository.GetById(id);

            if (planet is null) {

                return NotFound($"Planet with id {id} not found");
            
            
            }

            return Ok(new PlanetResponseDto
            {


                Id = planet.Id,
                Name = planet.Name,
                Description = planet.Desc,
                NbMoon = planet.NbMoon,
                DiscoveryDate = planet.DiscoveryDate,


            });        
        
        }

        [HttpPost]

        public IActionResult AddPlanet(PlanetRequestDto data) {

            Planet planetToAdd = new Planet()
            {
                Id = 0,
                Name = data.Name,
                Desc = data.Description,
                NbMoon = data.NbMoon,
                DiscoveryDate = data.DiscoveryDate,
                SolarSystemId = data.SolarSystemId,
            };

            Planet result = _planetRepository.Insert(planetToAdd);

            return CreatedAtAction(

                "GetPlanetsById",
                new { id = result.Id },
                result

            );

        
        
        }

    }
}
