using Demo.Repositry.Irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomar _context;
        public CustomerController(ICustomar customar)
        {
            _context = customar;
            
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.GetAllr());
        
        
        }

    }
}
