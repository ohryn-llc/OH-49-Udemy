using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoyalVilla_API.Data;
using System.Reflection.Metadata.Ecma335;
using RoyalVilla_API.Models;
using Microsoft.EntityFrameworkCore;

namespace RoyalVilla_API.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/villa")]
    [ApiController]
    public class VillaController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        public VillaController(ApplicationDbContext db)
        {

            _db = db;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Villa>>> GetVillas()
        {

            return Ok(await _db.Villa.ToListAsync());
        }
        //[HttpGet]
        ////[Route("/GetVillas")]
        ////[Route("/villas")]
        //public string GetVillas()
        //{

        //    return "Get all Villas";
        //}

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Villa>> GetVillasById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Villa ID must be greater than 0");

                }

                var villa  = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id);
                if (villa == null)
                {
                    return NotFound($"Villa with ID {id} was not found");
                }

                return Ok(villa);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred while retrieving villa with ID {id}: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Villa>> CreateVilla(Villa villa)
        {

            try
            {
                if (villa==null)
                {
                    return BadRequest("Villa data is required");

                }

                await _db.Villa.AddAsync(villa);
                await _db.SaveChangesAsync();
                return Ok(villa);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred while creating the villa: {ex.Message}");
            }
        }

        //[HttpGet("{id:int}/{name}")]
        //[HttpGet()] //if you have [FromQuery] or [FromHeader] in official method parameters, you don't need to specify the route in [HttpGet] attribute
        ////will only be available in query parameters in scalar, cannot use in URL
        //public string GetVillasById([FromQuery] int id, [FromHeader] string name)
        //{

        //    return "Get Villa: " + id + " " + name;
        //}



    }
}
