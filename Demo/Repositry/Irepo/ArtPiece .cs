using Demo.Models;

namespace Demo.Repositry.Irepo
{
    public interface IArtPiece: IGenaric<ArtPiece>
    {
        public Task<IEnumerable<object>> GetAllAt();
    }
}
