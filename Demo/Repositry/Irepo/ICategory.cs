using Demo.Models;

namespace Demo.Repositry.Irepo
{
    public interface ICategory :IGenaric<Category>
    {
        public Task<IEnumerable<object>> GetAalC();

    }
}
