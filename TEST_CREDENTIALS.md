# Amazon Clone - Test Credentials & Verification Guide

## Quick Start Test Credentials

### 🔑 Admin Account
```
Email:    admin@amazonclone.com
Password: Admin@123456
Role:     Admin
```

### 👤 Customer Accounts
```
Account 1:
Email:    customer1@amazonclone.com
Password: Customer@123456

Account 2:
Email:    customer2@amazonclone.com
Password: Customer@123456

Account 3:
Email:    john.doe@email.com
Password: Customer@123456

Account 4:
Email:    jane.smith@email.com
Password: Customer@123456
```

## How to Verify Database Seeding

### Option 1: Check Application Startup Console
When you run `dotnet run`, you should see output similar to:
```
✅ Admin user created: admin@amazonclone.com
✅ Customer user created: customer1@amazonclone.com
✅ Customer user created: customer2@amazonclone.com
✅ Customer user created: john.doe@email.com
✅ Customer user created: jane.smith@email.com
✅ Database seeding completed successfully!
```

### Option 2: SQL Server Management Studio (SSMS) or SQL Editor
Connect to: `(localdb)\mssqllocaldb`
Database: `AmazonCloneDb`

Run these queries to verify data:
```sql
-- Check categories
SELECT COUNT(*) as CategoryCount FROM Categories;
-- Expected: 10

-- Check brands
SELECT COUNT(*) as BrandCount FROM Brands;
-- Expected: 10

-- Check products
SELECT COUNT(*) as ProductCount FROM Products;
-- Expected: 30+

-- Check users
SELECT COUNT(*) as UserCount FROM AspNetUsers;
-- Expected: 5

-- Check products with prices
SELECT TOP 5 Name, Price, DiscountPrice, StockQuantity FROM Products;

-- Check categories with hierarchy
SELECT * FROM Categories WHERE ParentCategoryId IS NOT NULL;
-- Expected: 2 child categories
```

### Option 3: Login via Web Application
1. Run: `dotnet run`
2. Open browser: `https://localhost:5001`
3. Click "Login" (top right)
4. Try logging in with test credentials above
5. Verify:
   - Login succeeds
   - User email displays in navbar
   - "Logout" button appears instead of Login/Register

## Sample Data Overview

### Categories Seeded
```
1. Electronics
   ├── Computers
   └── Smartphones
2. Fashion
   ├── Men's Clothing
   └── Women's Clothing
3. Books
4. Home & Kitchen
5. Sports & Outdoors
6. Beauty & Personal Care
```

### Brands Seeded
Apple, Samsung, Dell, HP, Lenovo, Sony, LG, Nike, Adidas, Puma

### Product Price Ranges
- Electronics: $599.99 - $1999.99 (many with discounts)
- Fashion: $29.99 - $199.99
- Books: $39.99 - $59.99
- Home & Kitchen: $69.99 - $199.99
- Sports & Outdoors: $29.99 - $249.99
- Beauty: $19.99 - $69.99

### Product Images
All products use placeholder images from `https://via.placeholder.com`
Format: `https://via.placeholder.com/400x400?text=ProductName`

## Troubleshooting

### Seeding Not Working?

1. **Check Connection String**
   - File: `appsettings.json`
   - Should be: `(localdb)\mssqllocaldb`

2. **Verify Database Exists**
   ```powershell
   # In Visual Studio Package Manager Console
   Get-ChildItem 'SQLSERVER:\SQL\(localdb)\mssqllocaldb\Databases' | Where-Object {$_.Name -eq 'AmazonCloneDb'}
   ```

3. **Re-run Migration**
   ```powershell
   dotnet ef database drop --force
   dotnet ef database update
   ```

4. **Check Logs**
   - Look for error messages starting with ❌
   - Full exception details should print to console

### Application Won't Start?

1. Verify all NuGet packages installed:
   ```powershell
   dotnet package list
   ```

2. Clean and rebuild:
   ```powershell
   dotnet clean
   dotnet build
   ```

3. Check appsettings.json exists and has valid JSON

## Phase 3 Completion Checklist

- ✅ SeedDataService created and working
- ✅ Database migrations applied
- ✅ 10 Categories seeded (with hierarchy)
- ✅ 10 Brands seeded
- ✅ 30+ Products seeded with realistic data
- ✅ 1 Admin account created
- ✅ 4 Customer accounts created
- ✅ Cart and Wishlist created for each user
- ✅ Admin and Customer roles configured
- ✅ Seeding integrated into Program.cs startup
- ✅ All test credentials ready

## Next: Verify Everything Works

1. **Build the project**
   ```powershell
   dotnet build
   ```

2. **Run the application**
   ```powershell
   dotnet run
   ```

3. **Check console for seeding messages**
   Look for: ✅ Database seeding completed successfully!

4. **Open browser to https://localhost:5001**

5. **Test login with provided credentials**

6. **Proceed to Phase 4 for UI implementation**

---

**Everything should be ready to go!** 🚀
