using Demo.Dto;
using Demo.Models;
using Demo.Repositry.Irepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtPieceController : ControllerBase
    {
        private readonly IArtPiece _context;
        public ArtPieceController(IArtPiece art)
        {
            _context = art;
            
        }
        [HttpPost]
        public async Task<IActionResult> AddI(ArtPieceDto artPieceDto) 
        {
            ArtPiece art = new ArtPiece
            {
                Price = artPieceDto.Price,
                Description = artPieceDto.Description,
                CustomerID = artPieceDto.CustomerID,
                Title = artPieceDto.Title,
                Categories=artPieceDto.Categories.Select(n=> new Category
                {
                    Name = n.Name,
                    
                }).ToList(),

            };
            await _context.Add(art);
            await _context.Save();
            return Ok("secssfuly");
            
        
        
        
        }
        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            return Ok(await _context.GetAllAt());
        }
    }
}
