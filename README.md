# 🛍️ Product Management System

A full-featured **Product Management System** built with ASP.NET Core 10, Entity Framework Core, MySQL, and Razor Views for managing e-commerce product inventory.

## ✨ Features

- ✅ **Complete CRUD Operations** - Create, Read, Update, Delete products
- ✅ **Product Search** - Search by name or description
- ✅ **Category Filtering** - Filter products by category (Electronics, Clothing, Books, Home & Garden, Sports)
- ✅ **Image Support** - Product images with URL validation
- ✅ **Form Validation** - Server-side and client-side validation
- ✅ **Responsive Design** - Mobile-friendly UI with modern CSS
- ✅ **RESTful API** - JSON endpoints for product operations
- ✅ **Repository Pattern** - Clean architecture with separation of concerns

## 🛠️ Technology Stack

| Layer | Technology |
|-------|-----------|
| **Framework** | ASP.NET Core 10 MVC |
| **Database** | MySQL 8.0+ |
| **ORM** | Entity Framework Core 9.0 |
| **Database Provider** | Pomelo.EntityFrameworkCore.MySql 9.0.0 |
| **Frontend** | Razor Views (.cshtml), HTML5, CSS3 |
| **Validation** | Data Annotations + jQuery Validation |
| **Architecture** | Repository Pattern + Service Layer |

## 📁 Project Structure

```
MySqlDemo/
├── Controllers/
│   ├── HomeController.cs           # Home page
│   ├── ProductController.cs        # MVC CRUD operations
│   └── ProductsController.cs       # REST API endpoints
├── Models/
│   └── Product.cs                  # Product entity (Id, Name, Description, Price, Stock, Category, ImageUrl)
├── DTOs/
│   ├── ProductCreateDto.cs         # Create product request
│   ├── ProductUpdateDto.cs         # Update product request
│   └── ProductResponseDto.cs       # Product response
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext
├── Repositories/
│   ├── Interfaces/
│   │   └── IProductRepository.cs
│   └── ProductRepository.cs        # Data access layer
├── Services/
│   ├── Interfaces/
│   │   └── IProductService.cs
│   └── ProductService.cs           # Business logic layer
├── Configurations/
│   └── DatabaseConfig.cs           # Database configuration extension
├── Views/
│   ├── Home/
│   │   └── Index.cshtml            # Landing page
│   ├── Product/
│   │   ├── Index.cshtml            # Product list with search/filter
│   │   ├── Create.cshtml           # Add new product
│   │   ├── Edit.cshtml             # Edit product
│   │   └── Details.cshtml          # Product details
│   ├── Shared/
│   │   ├── _Layout.cshtml          # Main layout template
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewStart.cshtml
│   └── _ViewImports.cshtml         # Tag Helpers (REQUIRED)
├── wwwroot/
│   ├── css/
│   │   └── site.css                # Custom styles
│   └── js/
│       └── site.js                 # Custom JavaScript
├── Migrations/                     # EF Core migrations
├── appsettings.json                # Configuration (template)
├── Program.cs                      # Application entry point
├── SampleData.sql                  # 21 sample products with images
└── .env.example                    # Environment variables template
```

## 🚀 Getting Started

### Prerequisites

1. **.NET 10 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
2. **MySQL 8.0+** - [Download here](https://dev.mysql.com/downloads/mysql/)
3. **Visual Studio 2022** or **VS Code** (optional)
4. **Git** (optional)

### Installation Steps

#### 1. Clone or Download the Project

```bash
git clone <repository-url>
cd MySqlDemo
```

#### 2. Configure Database Connection

**Option A: Use appsettings.json (Development Only)**

Edit `appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=dotnet10_db;User=root;Password=YOUR_PASSWORD;"
  }
}
```

**Option B: Use Environment Variables (Recommended for Production)**

Copy `.env.example` to `.env` and update values:

```bash
cp .env.example .env
```

Edit `.env`:
```
DB_HOST=localhost
DB_NAME=dotnet10_db
DB_USER=root
DB_PASSWORD=YourSecurePassword
```

#### 3. Create Database

Open MySQL command line or MySQL Workbench and run:

```sql
CREATE DATABASE dotnet10_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

#### 4. Run Database Migration

Apply the Entity Framework migration to create tables:

```bash
dotnet ef database update
```

This creates the `Products` table with the following schema:

| Column | Type | Constraints |
|--------|------|-------------|
| Id | INT | PRIMARY KEY, AUTO_INCREMENT |
| Name | VARCHAR(200) | NOT NULL |
| Description | VARCHAR(1000) | NOT NULL |
| Price | DECIMAL(18,2) | NOT NULL |
| Stock | INT | NOT NULL |
| Category | VARCHAR(100) | NOT NULL |
| ImageUrl | VARCHAR(500) | NULL |
| CreatedAt | DATETIME | NOT NULL |
| UpdatedAt | DATETIME | NOT NULL |

#### 5. Insert Sample Data (Optional)

Insert 21 sample products with working images:

```bash
mysql -h localhost -u root -p dotnet10_db < SampleData.sql
```

Or use MySQL Workbench:
1. Open MySQL Workbench
2. Connect to `dotnet10_db`
3. File → Open SQL Script → Select `SampleData.sql`
4. Execute (⚡ icon)

**Sample Data Includes:**
- 7 Electronics (laptops, phones, cameras)
- 5 Clothing (shoes, jeans, jackets)
- 4 Books (bestsellers)
- 3 Home & Garden (appliances, plants)
- 2 Sports (yoga mats, dumbbells)

#### 6. Build and Run

```bash
dotnet build
dotnet run
```

The application will start at: **http://localhost:5160**

## 📱 Usage

### Web Interface

| Page | URL | Description |
|------|-----|-------------|
| **Home** | http://localhost:5160 | Landing page |
| **Product List** | http://localhost:5160/Product | View all products with search/filter |
| **Add Product** | http://localhost:5160/Product/Create | Create new product |
| **Edit Product** | http://localhost:5160/Product/Edit/{id} | Update existing product |
| **Product Details** | http://localhost:5160/Product/Details/{id} | View product details |
| **Delete Product** | http://localhost:5160/Product/Delete/{id} | Remove product |

### REST API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create new product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

#### API Example Requests

**Create Product (POST /api/products):**
```json
{
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse with USB receiver",
  "price": 29.99,
  "stock": 150,
  "category": "Electronics",
  "imageUrl": "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46"
}
```

**Update Product (PUT /api/products/1):**
```json
{
  "name": "Wireless Gaming Mouse",
  "description": "RGB gaming mouse with programmable buttons",
  "price": 59.99,
  "stock": 75,
  "category": "Electronics",
  "imageUrl": "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46"
}
```

### Swagger API Documentation

Access interactive API documentation at: **http://localhost:5160/swagger**

## 🏗️ Architecture

### Repository Pattern

```
Controller → Service → Repository → Database
```

**Benefits:**
- Separation of concerns
- Testability
- Maintainability
- Easy to swap data sources

### Data Flow

1. **Request** → Controller receives HTTP request
2. **Validation** → Model validation (Data Annotations)
3. **Business Logic** → Service layer processes request
4. **Data Access** → Repository interacts with database
5. **Response** → Controller returns view or JSON

## 🔧 Configuration

### Database Configuration

Connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=dotnet10_db;User=root;Password=YOUR_PASSWORD;"
  }
}
```

### Environment Variables

Create `.env` file (gitignored) for sensitive data:

```env
DB_HOST=localhost
DB_NAME=dotnet10_db
DB_USER=root
DB_PASSWORD=YourSecurePassword
ASPNETCORE_ENVIRONMENT=Development
```

## 📊 Database Schema

### Products Table

```sql
CREATE TABLE Products (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(200) NOT NULL,
    Description VARCHAR(1000) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    Category VARCHAR(100) NOT NULL,
    ImageUrl VARCHAR(500),
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NOT NULL
);
```

### Sample Query

```sql
-- Get all products in Electronics category
SELECT * FROM Products WHERE Category = 'Electronics' ORDER BY CreatedAt DESC;

-- Get products under $50
SELECT * FROM Products WHERE Price < 50.00;

-- Search products by name
SELECT * FROM Products WHERE Name LIKE '%laptop%';
```

## 🎨 Customization

### Add New Category

1. Update `Category` dropdown in views
2. Add category in `Create.cshtml` and `Edit.cshtml`
3. Update validation in `Product.cs` if needed

### Change Port

Edit `Properties/launchSettings.json`:

```json
{
  "applicationUrl": "http://localhost:YOUR_PORT"
}
```

### Add New Fields

1. Update `Product.cs` model
2. Create new migration: `dotnet ef migrations add AddNewField`
3. Apply migration: `dotnet ef database update`
4. Update views and DTOs

## 🐛 Troubleshooting

### Issue: "Cannot connect to MySQL server"

**Solution:**
- Check MySQL service is running
- Verify connection string in `appsettings.json`
- Test credentials: `mysql -u root -p`

### Issue: "Tag Helpers not working"

**Solution:**
- Ensure `_ViewImports.cshtml` exists in Views folder
- Contains: `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`

### Issue: "Migration failed"

**Solution:**
```bash
# Remove last migration
dotnet ef migrations remove

# Create fresh migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

### Issue: "Port 5160 already in use"

**Solution:**
```bash
# Find process using port
netstat -ano | findstr :5160

# Kill process (Windows)
taskkill /PID <process_id> /F

# Or change port in launchSettings.json
```

## 📦 NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore | 9.0.0 | ORM framework |
| Microsoft.EntityFrameworkCore.Design | 9.0.0 | EF Core tools |
| Pomelo.EntityFrameworkCore.MySql | 9.0.0 | MySQL provider |
| Swashbuckle.AspNetCore | 7.2.0 | Swagger/OpenAPI |

## 🔐 Security Best Practices

✅ **Never commit passwords** - Use `.gitignore` for `appsettings.Development.json`  
✅ **Use environment variables** - Store credentials in `.env` (gitignored)  
✅ **Validate input** - Server-side and client-side validation  
✅ **Use parameterized queries** - EF Core prevents SQL injection  
✅ **HTTPS in production** - Enable `app.UseHttpsRedirection()`  

## 🚀 Deployment

### Publish Application

```bash
dotnet publish -c Release -o ./publish
```

### Deploy to IIS

1. Install [.NET Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/10.0)
2. Copy `publish` folder to IIS wwwroot
3. Configure App Pool (.NET CLR Version: No Managed Code)
4. Update `appsettings.json` with production database

### Deploy to Linux/Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY ./publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "MySqlDemo.dll"]
```

## 📝 Development Commands

```bash
# Build project
dotnet build

# Run project
dotnet run

# Create migration
dotnet ef migrations add MigrationName

# Apply migration
dotnet ef database update

# Revert migration
dotnet ef database update PreviousMigrationName

# Remove last migration
dotnet ef migrations remove

# Clean build
dotnet clean

# Restore packages
dotnet restore
```

## 📄 License

This project is for educational purposes. Feel free to use and modify.

## 🤝 Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

## 📧 Support

For issues or questions:
- Create an issue in the repository
- Check troubleshooting section above

---

**Built with ❤️ using ASP.NET Core 10 and MySQL**

**Version:** 1.0.0  
**Last Updated:** December 2025
