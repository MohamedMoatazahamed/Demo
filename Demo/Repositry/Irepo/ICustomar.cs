using Demo.Models;

namespace Demo.Repositry.Irepo
{
    public interface ICustomar:IGenaric<Customer>
    {
        public Task<IEnumerable<object>> GetAllr();
    }
}
