using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieRental.Movie;
using MovieRental.Rental;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RentalController : ControllerBase
    {

        private readonly IRentalFeatures _features;

        public RentalController(IRentalFeatures features)
        {
            _features = features;
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Rental.Rental rental)
        {
            await _features.Save(rental);
            return Ok(rental);
        }


        [HttpGet("by-customer/{name}")]
        public async Task<IActionResult> GetByCustomer(string name)
        {
            var results = await _features.GetRentalsByCustomerName(name);
            return Ok(results);
        }



    }
}
