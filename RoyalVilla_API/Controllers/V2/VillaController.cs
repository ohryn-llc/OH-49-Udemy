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
    //[Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/villa")]
    //[ApiExplorerSettings(GroupName = "v2")]
    [ApiVersion("2.0")]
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
        public async Task<ActionResult<String>> GetVillas()
        {

            return "This is version 2 of the API";
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<String>> GetVillasById(int id)
        {
            return "This is version 2 of the API";
        }



    }
}
