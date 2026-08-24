using Microsoft.AspNetCore.Mvc;
using TravelAway.API.Data;
using TravelAway.API.Models;
using System;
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

        // GET: /api/Customer/GetAllPackageDetailsByPackageType?packagetype=
        [HttpGet("GetAllPackageDetailsByPackageType")]
        public IActionResult GetAllPackageDetailsByPackageType([FromQuery] string? packagetype = "")
        {
            try
            {
                if (string.IsNullOrEmpty(packagetype) || packagetype == "null" || packagetype.Trim() == "")
                {
                    return Ok(_context.Packages.ToList());
                }
                return Ok(_context.Packages.Where(p => p.PackageType.ToLower() == packagetype.ToLower()).ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, details = ex.InnerException?.Message });
            }
        }

        // GET: /api/Customer/GetPackageDetailsByPackageId?packId=1
        [HttpGet("GetPackageDetailsByPackageId")]
        [HttpGet("GetPackageDetailsByPackageId/{id}")]
        public IActionResult GetPackageDetailsByPackageId([FromQuery] int? packId, [FromQuery] int? id, int? routeId)
        {
            try
            {
                int targetId = packId ?? id ?? routeId ?? 0;

                if (targetId == 0)
                {
                    return BadRequest(new { message = "Invalid or missing Package ID." });
                }

                var package = _context.Packages.FirstOrDefault(p => p.PackageId == targetId);
                if (package == null)
                {
                    return NotFound(new { message = $"Package with ID {targetId} not found." });
                }

                return Ok(package);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: /api/Customer/CustomerLogin?email=...&password=...
        [HttpGet("CustomerLogin")]
        public IActionResult CustomerLogin(string email, string password)
        {
            try
            {
                var customer = _context.Customers.FirstOrDefault(c => c.EmailId == email && c.Password == password);
                if (customer != null)
                {
                    return Ok(customer);
                }
                return Ok((Customer)null);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST: /api/Customer/AddCustomer
        [HttpPost("AddCustomer")]
        public IActionResult AddCustomer([FromBody] Customer customer)
        {
            try
            {
                if (customer == null) return BadRequest("Invalid customer data.");

                _context.Customers.Add(customer);
                _context.SaveChanges();
                return Ok(true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // PUT: /api/Customer/UpdateCustomer
        [HttpPut("UpdateCustomer")]
        public IActionResult UpdateCustomer([FromBody] Customer customer)
        {
            try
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
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}