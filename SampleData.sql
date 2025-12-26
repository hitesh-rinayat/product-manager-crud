-- Insert 21 Sample Products into the Products table
-- Run this script in your MySQL database (dotnet10_db)

USE dotnet10_db;

-- Electronics Category (7 products)
INSERT INTO Products (Name, Description, Price, Stock, Category, ImageUrl, CreatedAt, UpdatedAt) VALUES
('Laptop Dell XPS 15', 'High-performance laptop with Intel i7, 16GB RAM, 512GB SSD, 15.6 inch 4K display', 1299.99, 25, 'Electronics', 'https://images.unsplash.com/photo-1593642632823-8f785ba67e45?w=400', NOW(), NOW()),
('iPhone 15 Pro', 'Latest Apple smartphone with A17 Pro chip, 256GB storage, Pro camera system', 999.99, 50, 'Electronics', 'https://images.unsplash.com/photo-1592286927505-4fd30d408216?w=400', NOW(), NOW()),
('Samsung 55" 4K Smart TV', 'Crystal UHD 4K TV with HDR, Smart Hub, and Alexa built-in', 549.99, 15, 'Electronics', 'https://images.unsplash.com/photo-1593359677879-a4bb92f829d1?w=400', NOW(), NOW()),
('Sony WH-1000XM5 Headphones', 'Premium noise-canceling wireless headphones with 30-hour battery life', 349.99, 40, 'Electronics', 'https://images.unsplash.com/photo-1545127398-14699f92334b?w=400', NOW(), NOW()),
('iPad Air 5th Gen', 'Apple tablet with M1 chip, 10.9-inch Liquid Retina display, 64GB', 599.99, 30, 'Electronics', 'https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400', NOW(), NOW()),
('Nintendo Switch OLED', 'Gaming console with 7-inch OLED screen, enhanced audio, 64GB storage', 349.99, 35, 'Electronics', 'https://images.unsplash.com/photo-1578303512597-81e6cc155b3e?w=400', NOW(), NOW()),
('Canon EOS R50 Camera', 'Mirrorless camera with 24.2MP sensor, 4K video, perfect for content creators', 799.99, 12, 'Electronics', 'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=400', NOW(), NOW());

-- Clothing Category (5 products)
INSERT INTO Products (Name, Description, Price, Stock, Category, ImageUrl, CreatedAt, UpdatedAt) VALUES
('Nike Air Max Sneakers', 'Comfortable running shoes with Air Max cushioning, available in multiple colors', 129.99, 60, 'Clothing', 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400', NOW(), NOW()),
('Levi''s 501 Original Jeans', 'Classic straight-fit jeans, 100% cotton denim, timeless design', 69.99, 80, 'Clothing', 'https://images.unsplash.com/photo-1542272604-787c3835535d?w=400', NOW(), NOW()),
('North Face Puffer Jacket', 'Insulated winter jacket with water-resistant shell, hood included', 189.99, 25, 'Clothing', 'https://images.unsplash.com/photo-1551028719-00167b16eac5?w=400', NOW(), NOW()),
('Adidas Ultraboost Shoes', 'Premium running shoes with Boost cushioning and Primeknit upper', 179.99, 45, 'Clothing', 'https://images.unsplash.com/photo-1515955656352-a1fa3ffcd111?w=400', NOW(), NOW()),
('Cotton T-Shirt Pack (3)', 'Set of 3 premium cotton t-shirts in assorted colors, soft and comfortable', 34.99, 100, 'Clothing', 'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400', NOW(), NOW());

-- Books Category (4 products)
INSERT INTO Products (Name, Description, Price, Stock, Category, ImageUrl, CreatedAt, UpdatedAt) VALUES
('Atomic Habits by James Clear', 'Bestselling book on building good habits and breaking bad ones', 16.99, 150, 'Books', 'https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400', NOW(), NOW()),
('The Psychology of Money', 'Morgan Housel''s guide to understanding wealth and financial decision-making', 18.99, 120, 'Books', 'https://images.unsplash.com/photo-1543002588-bfa74002ed7e?w=400', NOW(), NOW()),
('Sapiens: A Brief History', 'Yuval Noah Harari''s exploration of human history and evolution', 19.99, 90, 'Books', 'https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400', NOW(), NOW()),
('Clean Code - Robert Martin', 'Essential guide for software developers on writing clean, maintainable code', 42.99, 65, 'Books', 'https://images.unsplash.com/photo-1532012197267-da84d127e765?w=400', NOW(), NOW());

-- Home & Garden Category (3 products)
INSERT INTO Products (Name, Description, Price, Stock, Category, ImageUrl, CreatedAt, UpdatedAt) VALUES
('KitchenAid Stand Mixer', 'Professional 5-quart stand mixer with 10 speeds and multiple attachments', 379.99, 20, 'Home & Garden', 'https://images.unsplash.com/photo-1570222094114-d054a817e56b?w=400', NOW(), NOW()),
('Dyson V15 Vacuum Cleaner', 'Cordless stick vacuum with laser detection and HEPA filtration', 649.99, 18, 'Home & Garden', 'https://images.unsplash.com/photo-1558317374-067fb5f30001?w=400', NOW(), NOW()),
('Indoor Plant Collection (5)', 'Set of 5 low-maintenance houseplants including snake plant and pothos', 89.99, 35, 'Home & Garden', 'https://images.unsplash.com/photo-1459411552884-841db9b3cc2a?w=400', NOW(), NOW());

-- Sports Category (2 products)
INSERT INTO Products (Name, Description, Price, Stock, Category, ImageUrl, CreatedAt, UpdatedAt) VALUES
('Yoga Mat Premium', 'Extra thick 6mm yoga mat with carrying strap, non-slip surface', 39.99, 75, 'Sports', 'https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=400', NOW(), NOW()),
('Adjustable Dumbbell Set', '5-52.5 lbs adjustable dumbbells, space-saving design, perfect for home gym', 299.99, 22, 'Sports', 'https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=400', NOW(), NOW());

-- Verify the inserts
SELECT 'Total Products Inserted:' as Message, COUNT(*) as Count FROM Products;

-- Show all products by category
SELECT Category, COUNT(*) as ProductCount FROM Products GROUP BY Category ORDER BY ProductCount DESC;
