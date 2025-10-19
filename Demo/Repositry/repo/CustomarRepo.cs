using Demo.Date;
using Demo.Models;
using Demo.Repositry.Irepo;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Demo.Repositry.repo
{
    public class CustomarRepo :GenaircRepo<Customer>,ICustomar
    {
        public CustomarRepo(Appdbconntext appdbconntext) :base(appdbconntext) { }

        async Task<IEnumerable<object>> ICustomar.GetAllr()
        {
        var mo=  await _context.Customers.Include(i=>i.LoyaltyCard).Include(u=>u.ArtPieces).OrderByDescending(o=>o.ArtPieces.Sum(c => c.Price)).Select(m=> new 
        {
           id =  m.Id,
           m.Name,
           m.EmailAddress,
          

         

            
         mo = m.ArtPieces.Select(i=> new{

                m.Name,
                m.LoyaltyCard.CardNumber,
              total_amount=  m.ArtPieces.Count,
                m.EmailAddress,
                    m.Phone,
                
            }).ToList() 
        }).ToListAsync();
            if (mo == null)
            {
                return null;
             

            }
            return mo;


        }
    }
}
