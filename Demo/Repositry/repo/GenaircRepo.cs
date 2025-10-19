using Demo.Date;
using Demo.Repositry.Irepo;
using Microsoft.EntityFrameworkCore;

namespace Demo.Repositry.repo
{
    public class GenaircRepo<T> : IGenaric<T> where T : class
    {
        protected readonly Appdbconntext _context;
        public GenaircRepo(Appdbconntext appdbconntext)
        {
            _context = appdbconntext;
            
        }
        public async Task Add(T item)
        {
           await _context.Set<T>().AddAsync(item);
        }

        public async Task Delete(T item)
        {
            _context .Set<T>().Remove(item);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
        return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetID(int id)
        {
        var g=await _context.Set<T>().FindAsync(id);
            return g;
        }

        public async Task Save()
        {
           await _context.SaveChangesAsync();   
        }

        public async Task update(T item)
        {
           _context.Set<T>().Update(item);
        }
    }
}
