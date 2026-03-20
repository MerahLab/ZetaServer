namespace ZetaServer.Models
{
    public interface IStoreRepository
    {
        IQueryable<Product> Products { get; }

    }
}
