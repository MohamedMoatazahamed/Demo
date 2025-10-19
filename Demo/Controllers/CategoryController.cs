using Demo.Repositry.Irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategory _context;
        public CategoryController(ICategory category)
        {
            _context = category;
            
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteCat(int id)
        {
            var mo=await _context.GetID(id);
            if (mo != null)
            {
                _context.Delete(mo);
                await _context.Save();
                return Ok("Yes");
            }
            return Ok("No");
        }
        [HttpGet
            ]
        public async Task<ActionResult> GetCat()
        {
            return Ok(await _context.GetAalC());
        }
    }
}
