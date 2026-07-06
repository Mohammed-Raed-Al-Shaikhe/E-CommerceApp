using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Context;

namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    private IGenericRepository<Category>?      _categories;
    private IGenericRepository<Brand>?         _brands;
    private IGenericRepository<Product>?       _products;
    private IGenericRepository<ProductImage>?  _productImages;
    private IGenericRepository<Order>?         _orders;
    private IGenericRepository<OrderDetail>?   _orderDetails;
    private IGenericRepository<Review>?        _reviews;
    private IGenericRepository<Wishlist>?      _wishlists;
    private IGenericRepository<CustomerAddress>? _customerAddresses;

    public UnitOfWork(AppDbContext db) => _db = db;

    public IGenericRepository<Category>       Categories        => _categories        ??= new GenericRepository<Category>(_db);
    public IGenericRepository<Brand>          Brands            => _brands            ??= new GenericRepository<Brand>(_db);
    public IGenericRepository<Product>        Products          => _products          ??= new GenericRepository<Product>(_db);
    public IGenericRepository<ProductImage>   ProductImages     => _productImages     ??= new GenericRepository<ProductImage>(_db);
    public IGenericRepository<Order>          Orders            => _orders            ??= new GenericRepository<Order>(_db);
    public IGenericRepository<OrderDetail>    OrderDetails      => _orderDetails      ??= new GenericRepository<OrderDetail>(_db);
    public IGenericRepository<Review>         Reviews           => _reviews           ??= new GenericRepository<Review>(_db);
    public IGenericRepository<Wishlist>       Wishlists         => _wishlists         ??= new GenericRepository<Wishlist>(_db);
    public IGenericRepository<CustomerAddress> CustomerAddresses => _customerAddresses ??= new GenericRepository<CustomerAddress>(_db);

    public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();
    public void Dispose() => _db.Dispose();
}
