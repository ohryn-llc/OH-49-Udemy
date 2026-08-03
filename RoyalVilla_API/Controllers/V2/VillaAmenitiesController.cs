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

namespace RoyalVilla_API.Controllers.V2
{
    [Route("api/v{version:apiVersion}/villa-amenities")]
    //[Route("api/villa-amenities")]
    //[ApiExplorerSettings(GroupName = "v1")]
    [ApiVersion("2.0")]
    [ApiController]
    //[Authorize(Roles = "Customer,Admin")]
    public class VillaAmenitiesController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public VillaAmenitiesController(ApplicationDbContext db, IMapper mapper)
        {

            _db = db;
            _mapper = mapper;
        }
        [HttpGet]
        //[Authorize(Roles ="Admin")]//wiill override the class level authorization at controller level
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        //adding these tags will display in scalar what are the possible responses for API endpoint
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaAmenitiesDTO>>>> GetVillaAmenities()
        {

            var villas = await _db.VillaAmenities.ToListAsync();
            var DTOResponseVillaAmenities = _mapper.Map<List<VillaAmenitiesDTO>>(villas);
            var response = ApiResponse<IEnumerable<VillaAmenitiesDTO>>.Ok(DTOResponseVillaAmenities, "Villa amenities retrieved successfully");

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        //[Authorize(Roles = "Customer,Admin")]
        //[AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> GetVillaAmenitiesById(int id)
        {
            try
            {
                if (id <= 0)
                {

                    return NotFound(ApiResponse<object>.NotFound("Villa amenity ID must be greater than 0"));
                }

                var villaAmenities = await _db.VillaAmenities.FirstOrDefaultAsync(v => v.Id == id);
                if(villaAmenities == null)
                    return BadRequest(ApiResponse<object>.BadRequest("Villa amenity not found"));

                var DTOResponseVillaAmenities = _mapper.Map<VillaAmenitiesDTO>(villaAmenities);
                var response = ApiResponse<VillaAmenitiesDTO>.Ok(DTOResponseVillaAmenities, "Villa amenityretrieved successfully");
                return Ok(response);

            }
            catch (Exception e)
            {
                var errorResponse = ApiResponse<VillaDTO>.Error("An error occurred while retrieving the villa amenity.", 500, e.Message);
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> CreateVillaAmenities(VillaAmenitiesCreateDTO villaAmenitiesDTO)
        {

            try
            {
                if (villaAmenitiesDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa amenity data is required"));
                }

                var villaExists = await _db.Villa.FirstOrDefaultAsync(u => u.Id == villaAmenitiesDTO.VillaId); //check if villa with same id exists

                if (villaExists == null)
                {

                    return NotFound(ApiResponse<object>.NotFound($"A villa with the id {villaAmenitiesDTO.VillaId} was not found."));
                }

                VillaAmenities villaAmenities = _mapper.Map<VillaAmenities>(villaAmenitiesDTO);
                villaAmenities.CreatedDate = DateTime.Now;

                await _db.VillaAmenities.AddAsync(villaAmenities);
                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaAmenitiesDTO>.CreatedAt(_mapper.Map<VillaAmenitiesDTO>(villaAmenities), "Villa amenity created successfully");
                return CreatedAtAction(nameof(CreateVillaAmenities), new { id = villaAmenities.Id }, response);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while creating the villa amenities:", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> UpdateVillaAmenities(int id, VillaAmenitiesUpdateDTO villaAmenitiesDTO)
        {

            try
            {
                if (villaAmenitiesDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa amenity data is required"));

                }

                if (id != villaAmenitiesDTO.Id)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa amenity ID mismatch"));
                }

                var villaExists = await _db.Villa.FirstOrDefaultAsync(u => u.Id == villaAmenitiesDTO.VillaId); //check if villa with same id exists

                if (villaExists == null)
                {

                    return Conflict(ApiResponse<object>.Conflict($"A villa with the id {villaAmenitiesDTO.VillaId} does not exist."));
                }

                var existingVillaAmenities = await _db.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id); //check if villa exists

                if (existingVillaAmenities == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa amenity with ID {id} was not found"));
                }

                _mapper.Map(villaAmenitiesDTO, existingVillaAmenities);

                existingVillaAmenities.UpdatedDate = DateTime.Now;

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaAmenitiesDTO>.Ok(_mapper.Map<VillaAmenitiesDTO>(existingVillaAmenities), "Villa amenity updated successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while updating the villa amenity:", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaAmenitiesDTO>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> DeleteVillaAmenities(int id)
        {

            try
            {

                var existingVillaAmenities = await _db.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id); //check if villa exists

                if (existingVillaAmenities == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa amenity with ID {id} was not found"));
                }

                _db.VillaAmenities.Remove(existingVillaAmenities);

                await _db.SaveChangesAsync();

                var response = ApiResponse<VillaAmenitiesDTO>.NoContent("Villa amenity deleted successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error("An error occurred while deleting the villa amenity:", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
        }


    }
}
