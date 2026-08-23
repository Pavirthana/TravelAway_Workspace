using Microsoft.AspNetCore.Mvc;
using TravelAway.API.Data;
using TravelAway.API.Models;
using System.Linq;

namespace TravelAway.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly TravelAwayDbContext _context;

        public CustomerController(TravelAwayDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllPackageDetailsByPackageType")]
        public IActionResult GetAllPackageDetailsByPackageType([FromQuery] string? packagetype = "")
        {
            if (string.IsNullOrEmpty(packagetype) || packagetype == "null" || packagetype.Trim() == "")
            {
                return Ok(_context.Packages.ToList());
            }
            return Ok(_context.Packages.Where(p => p.PackageType.ToLower() == packagetype.ToLower()).ToList());
        }

        [HttpGet("GetPackageDetailsByPackageId")]
        public IActionResult GetPackageDetailsByPackageId([FromQuery] int packId)
        {
            var package = _context.Packages.FirstOrDefault(p => p.PackageId == packId);
            if (package == null)
            {
                return NotFound(new { message = "Package not found." });
            }
            return Ok(package);
        }

        [HttpGet("CustomerLogin")]
        public IActionResult CustomerLogin(string email, string password)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.EmailId == email && c.Password == password);
            if (customer != null)
            {
                return Ok(customer);
            }
            return Ok((Customer)null);
        }

        [HttpPost("AddCustomer")]
        public IActionResult AddCustomer([FromBody] Customer customer)
        {
            if (customer == null) return BadRequest("Invalid customer data.");

            _context.Customers.Add(customer);
            _context.SaveChanges();
            return Ok(true);
        }

        [HttpPut("UpdateCustomer")]
        public IActionResult UpdateCustomer([FromBody] Customer customer)
        {
            if (customer == null) return BadRequest("Invalid customer data.");

            var existing = _context.Customers.Find(customer.CustomerId);
            if (existing == null) return NotFound("Customer not found.");

            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.EmailId = customer.EmailId;
            existing.Password = customer.Password;
            existing.Dob = customer.Dob;
            existing.Gender = customer.Gender;
            existing.Contactno = customer.Contactno;
            existing.Cusaddress = customer.Cusaddress;

            _context.SaveChanges();
            return Ok(true);
        }
    }
}