using Microsoft.AspNetCore.Mvc;
using TravelAway.API.Data;
using TravelAway.API.Models;
using System.Linq;

namespace TravelAway.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly TravelAwayDbContext _context;

        public AdminController(TravelAwayDbContext context)
        {
            _context = context;
        }

        [HttpGet("EmployeeLogin")]
        public IActionResult EmployeeLogin(string email, string password)
        {
            bool isValid = (email.ToLower() == "admin@infosys.com" && password == "admin");
            return Ok(isValid);
        }

        [HttpPost("AddVehicle")]
        public IActionResult AddVehicle([FromBody] Vehicle vehicle)
        {
            if (vehicle == null) return BadRequest("Invalid vehicle data.");
            _context.Vehicles.Add(vehicle);
            _context.SaveChanges();
            return Ok(true);
        }

        [HttpGet("GetAllVehicles")]
        public IActionResult GetAllVehicles()
        {
            return Ok(_context.Vehicles.ToList());
        }

        [HttpPost("AddHotel")]
        public IActionResult AddHotel([FromBody] Hotel hotel)
        {
            if (hotel == null) return BadRequest("Invalid hotel data.");
            _context.Hotels.Add(hotel);
            _context.SaveChanges();
            return Ok(true);
        }

        [HttpGet("GetAllHotel")]
        public IActionResult GetAllHotel()
        {
            return Ok(_context.Hotels.ToList());
        }
    }
}