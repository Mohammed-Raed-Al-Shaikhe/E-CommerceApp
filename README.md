# E-Commerce Full-Stack Solution

## Architecture
Same Clean Architecture as E-Restaurant:
- **ECommerce.API** — Controllers, Middleware
- **ECommerce.Application** — Interfaces, Services
- **ECommerce.Domain** — Entities, DTOs, Enums
- **ECommerce.Infrastructure** — AppDbContext, Repositories, UnitOfWork

## How to Run

### Backend (.NET 8)
```
cd ECommerce/ECommerce.API
dotnet ef migrations add InitialCreate --project ../ECommerce.Infrastructure
dotnet ef database update
dotnet run
```
API runs at: https://localhost:7001
Swagger: https://localhost:7001/swagger

### Admin Portal (Angular 20)
```
cd ecommerce-admin
npm install
ng serve        → http://localhost:4200
```

### Customer Website (Angular 20)
```
cd ecommerce-customer
npm install
ng serve --port 4201  → http://localhost:4201
```

## First Steps
1. Run backend + migrations
2. Register admin user via Swagger POST /api/auth/register
3. Run SEED_DATA.sql to assign Admin role (update UserId from DB)
4. Login to admin portal
5. Add categories, brands, products
6. Test customer website

## API Endpoints
- Auth: register, login, verify-email, forgot-password, reset-password, change-password
- Categories: CRUD (public read, Admin write)
- Brands: CRUD (public read, Admin write)
- Products: CRUD + search + reviews + related (public read, Admin write)
- Orders: place (Customer), manage (Admin), review (Customer)
- Wishlist: get/add/remove/toggle (Customer)
- Customers: manage (Admin), profile/addresses (Customer)
- Dashboard: sales & products dashboards (Admin)
