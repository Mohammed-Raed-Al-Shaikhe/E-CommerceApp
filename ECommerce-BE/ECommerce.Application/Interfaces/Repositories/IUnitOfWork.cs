using ECommerce.Domain.Entities;
namespace ECommerce.Application.Interfaces.Repositories;
public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Category>     Categories    { get; }
    IGenericRepository<Brand>        Brands        { get; }
    IGenericRepository<Product>      Products      { get; }
    IGenericRepository<ProductImage> ProductImages { get; }
    IGenericRepository<Order>        Orders        { get; }
    IGenericRepository<OrderDetail>  OrderDetails  { get; }
    IGenericRepository<Review>       Reviews       { get; }
    IGenericRepository<Wishlist>     Wishlists     { get; }
    IGenericRepository<CustomerAddress> CustomerAddresses { get; }
    Task<int> SaveChangesAsync();
}
