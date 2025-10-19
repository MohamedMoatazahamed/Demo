using Demo.Date;
using Demo.Models;
using Demo.Repositry.Irepo;
using Microsoft.EntityFrameworkCore;

namespace Demo.Repositry.repo
{
    public class ArtPieceRepo:GenaircRepo<ArtPiece>,IArtPiece
    {
        public ArtPieceRepo(Appdbconntext appdbconntext) : base(appdbconntext) { }

        public async Task<IEnumerable<object>> GetAllAt()
        {
          var mo= await _context.ArtPieces.Include(i=>i.Customer).Include(i=>i.Categories).OrderByDescending(i=>i.Price).ToListAsync();
            return mo;
        }
    }
}
