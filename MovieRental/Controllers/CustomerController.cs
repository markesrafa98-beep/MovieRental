using Microsoft.AspNetCore.Mvc;
using MovieRental.Data;
using MovieRental.Rental;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly MovieRentalDbContext _context;

        public CustomerController(MovieRentalDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            _context.Customer.Add(customer);

            await _context.SaveChangesAsync();
            return Ok(customer);
        }

    }
}
