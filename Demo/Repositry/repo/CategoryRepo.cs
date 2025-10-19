using Demo.Date;
using Demo.Models;
using Demo.Repositry.Irepo;
using Microsoft.EntityFrameworkCore;

namespace Demo.Repositry.repo
{
    public class CategoryRepo:GenaircRepo<Category> ,ICategory
    {
        public CategoryRepo(Appdbconntext appdbconntext) :base(appdbconntext) { }

        public async Task<IEnumerable<object>> GetAalC()
        {
        var mo=await _context.Categories.Include(i=>i.ArtPieces).Select(i=>new
        {
            i.Id,
            i.Name,
            art_pases=i.ArtPieces.Select(o=>new
            {
                o.Id,
                o.Description,
                o.Title,
                o.Price,
               totat=o.Categories.Count()


            }).ToList(),

        }).ToListAsync();
            return mo;
        }
    }
}
