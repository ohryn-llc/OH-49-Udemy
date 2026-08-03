using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla.DTO;
using RoyalVilla_API.Data;
using RoyalVilla_API.Models;
using System.Reflection.Metadata.Ecma335;

namespace RoyalVilla_API.Controllers.V1
{
    //[Route("api/[controller]")]
    //[Route("api/v1/villa")]
    [Route("api/v{version:apiVersion}/villa")]
    //[ApiExplorerSettings(GroupName = "v1")]
    [ApiVersion("1.0")]
    //[ApiVersion("2.0")]
    [ApiController]
    //[Authorize]
    //[Authorize(Roles = "Admin")]
    public class VillaController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public VillaController(ApplicationDbContext db, IMapper mapper)
        {

            _db = db;
            _mapper = mapper;
        }
        [HttpGet]
        //[Authorize(Roles ="Admin")]//wiill override the class level authorization at controller level
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        //adding these tags will display in scalar what are the possible responses for API endpoint
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaDTO>>>> GetVillas()
        {

            var villas = await _db.Villa.ToListAsync();
            var dtoresponsevilla = _mapper.Map<List<VillaDTO>>(villas);
            var response = ApiResponse<IEnumerable<VillaDTO>>.Ok(dtoresponsevilla, "Villas retrieved successfully");

            return Ok(response);
            //return Ok(await _db.Villa.ToListAsync());
        }
        //[HttpGet]
        ////[Route("/GetVillas")]
        ////[Route("/villas")]
        //public string GetVillas()
        //{

        //    return "Get all Villas";
        //}

        [HttpGet("{id:int}")]
        //[Authorize(Roles = "Customer,Admin")]
        //[AllowAnonymous]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> GetVillasById(int id)
        {
            try
            {
                if (id <= 0)
                {

                    return NotFound(ApiResponse<object>.NotFound("Villa ID must be greater than 0"));
                    //return BadRequest("Villa ID must be greater than 0");
                    //return new ApiResponse<VillaDTO>()
                    //{

                    //    StatusCode = 400,
                    //    Errors = new { message = "Villa ID must be greater than 0" },
                    //    Success = false,
                    //    Message = "Bad Request"
                    //};
                }

                var villa  = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id);
                if (villa == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} was not found"));
                }

                return Ok(ApiResponse<VillaDTO>.Ok(_mapper.Map<VillaDTO>(villa), "Villa retrieved successfully"));
                //return Ok(_mapper.Map<VillaDTO>(villa));
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while retrieving the villa:", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> CreateVilla(VillaCreateDTO villaDTO)
        {

            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa data is required"));
                }

                var duplicateVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower()); //check if villa with same name exists

                if (duplicateVilla != null)
                {

                    return Conflict(ApiResponse<object>.Conflict($"A villa with the name {villaDTO.Name} already exists."));
                }

                //Villa villa = new Villa() { 
                //    Name = villaDTO.Name,
                //    Details = villaDTO.Details,
                //    Rate = villaDTO.Rate,
                //    Sqft = villaDTO.Sqft,
                //    Occupancy = villaDTO.Occupancy,
                //    ImageUrl = villaDTO.ImageUrl,
                //    CreatedDate = DateTime.Now
                //    //do not need id to be populated, will auto add
                //};
                Villa villa = _mapper.Map<Villa>(villaDTO);
            

                await _db.Villa.AddAsync(villa);
                await _db.SaveChangesAsync();
                var response = ApiResponse<VillaDTO>.CreatedAt(_mapper.Map<VillaDTO>(villa), "Villa created successfully");
                return CreatedAtAction(nameof(CreateVilla), new { id = villa.Id }, response);
                //return CreatedAtAction(nameof(CreateVilla), new { id = villa.Id }, _mapper.Map<VillaDTO>(villa));
                //return CreatedAtAction(nameof(CreateVilla), new {id=villa.Id});//returns id of newly created villa while creating object
                //return CreatedAtAction(nameof(CreateVilla), new { id = villa.Id }, villa);//returns id and complete object of new villa while creating object
                //return Ok(villaDTO);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while creating the villa:", 500, ex.Message);
                return StatusCode(500, errorResponse);

                //return StatusCode(StatusCodes.Status500InternalServerError, $"An error occurred while creating the villa: {ex.Message}");
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> UpdateVilla(int id, VillaUpdateDTO villaDTO)
        {

            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa data is required"));

                }

                if(id != villaDTO.Id)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa ID mismatch"));
                }

                var existingVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id); //check if villa exists

                if(existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} was not found"));
                }

                var duplicateVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower() && u.Id != id); //check if villa with same name exists

                if(duplicateVilla != null)
                {

                    return Conflict(ApiResponse<object>.Conflict($"A villa with the name {villaDTO.Name} already exists."));
                }
                _mapper.Map(villaDTO,existingVilla);

                existingVilla.UpdatedDate = DateTime.Now;

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaDTO>.Ok(_mapper.Map<VillaDTO>(existingVilla), "Villa updated successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while updating the villa:", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> DeleteVilla(int id)
        {

            try
            {

                var existingVilla = await _db.Villa.FirstOrDefaultAsync(u => u.Id == id); //check if villa exists

                if (existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} was not found"));
                }

                _db.Villa.Remove(existingVilla);

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaDTO>.Ok(_mapper.Map<VillaDTO>(existingVilla), "Villa deleted successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while deleting the villa:", 500, ex.Message);
                return StatusCode(500, errorResponse);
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
