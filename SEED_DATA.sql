USE ECommerceDb;

-- Admin user setup
-- Run after first dotnet run (roles auto-created)
-- First register admin via Swagger: POST /api/auth/register
-- Email: admin@store.com, Password: Admin#12345
-- Then run this to assign Admin role:
-- Find the user ID from AspNetUsers where Email = 'admin@store.com'
-- INSERT INTO AspNetUserRoles (UserId, RoleId)
-- SELECT u.Id, r.Id FROM AspNetUsers u, AspNetRoles r WHERE u.Email='admin@store.com' AND r.Name='Admin';

-- Brands
INSERT INTO Brands (NameEn, NameAr, ImageUrl, IsActive, CreatedAt) VALUES
('Samsung', N'سامسونج', NULL, 1, GETUTCDATE()),
('Apple',   N'أبل',     NULL, 1, GETUTCDATE()),
('Sony',    N'سوني',    NULL, 1, GETUTCDATE()),
('LG',      N'ال جي',   NULL, 1, GETUTCDATE()),
('Nike',    N'نايك',    NULL, 1, GETUTCDATE());

-- Categories
INSERT INTO Categories (NameEn, NameAr, DescriptionEn, DescriptionAr, ImageUrl, IsActive, CreatedAt) VALUES
('Electronics',  N'إلكترونيات',  'Electronic devices and gadgets', N'الأجهزة الإلكترونية', NULL, 1, GETUTCDATE()),
('Smartphones',  N'هواتف ذكية',  'Mobile phones and accessories', N'الهواتف المحمولة',     NULL, 1, GETUTCDATE()),
('Clothing',     N'ملابس',       'Fashion and apparel',           N'الموضة والملبوسات',    NULL, 1, GETUTCDATE()),
('Shoes',        N'أحذية',       'Footwear for all occasions',    N'الأحذية لجميع المناسبات', NULL, 1, GETUTCDATE()),
('Home Decor',   N'ديكور منزلي', 'Home decoration items',         N'مستلزمات الديكور المنزلي', NULL, 1, GETUTCDATE());

-- Products
INSERT INTO Products (NameEn, NameAr, DescriptionEn, DescriptionAr, Price, TaxPercentage, CategoryId, BrandId, IsAvailable, CreatedAt, UpdatedAt) VALUES
('Samsung Galaxy S24',   N'سامسونج جالاكسي S24',   'Latest Samsung flagship', N'أحدث هواتف سامسونج',   799.00, 16, 2, 1, 1, GETUTCDATE(), GETUTCDATE()),
('iPhone 15 Pro',        N'آيفون 15 برو',          'Apple flagship phone',    N'هاتف آبل الرائد',      999.00, 16, 2, 2, 1, GETUTCDATE(), GETUTCDATE()),
('Sony WH-1000XM5',     N'سوني WH-1000XM5',        'Noise cancelling headphones', N'سماعات عازلة للضوضاء', 349.00, 16, 1, 3, 1, GETUTCDATE(), GETUTCDATE()),
('LG OLED 55"',         N'شاشة LG OLED 55 بوصة',   '4K Smart TV',            N'تلفاز ذكي 4K',         1200.00, 16, 1, 4, 1, GETUTCDATE(), GETUTCDATE()),
('Nike Air Max 270',     N'نايك اير ماكس 270',     'Comfortable running shoes', N'أحذية رياضية مريحة',  120.00, 10, 4, 5, 1, GETUTCDATE(), GETUTCDATE());
