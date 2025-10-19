namespace Demo.Repositry.Irepo
{
    public interface IGenaric< T> where T : class
    {
        public Task<IEnumerable<T>> GetAll();
        public Task<T> GetID(int id);
        public Task Add(T item);    
        public Task Delete(T item);
        public Task update(T item);
        public Task Save();
    }
}
