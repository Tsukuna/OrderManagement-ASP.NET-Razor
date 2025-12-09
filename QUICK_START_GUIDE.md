# Quick Start Guide - Order Management System

## 🚀 Get Started in 5 Minutes

### Step 1: Database Setup (2 minutes)
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to: `DESKTOP-295DC70\SQLEXPRESS`
3. Open file: `ASP.NET Web App Core (Razor)\Database\CreateDatabase.sql`
4. Click **Execute** (F5)
5. ✅ Database `OrderManagementDB` is now ready!

### Step 2: Run the Application (1 minute)
```bash
cd "d:\.NET Projects\ASP.NET Web App Core (Razor)\ASP.NET Web App Core (Razor)"
dotnet run
```

**Or** press **F5** in Visual Studio

### Step 3: Login (30 seconds)
1. Open browser: `https://localhost:5001`
2. Login with:
   - **Username**: `admin`
   - **Password**: `admin123`
3. ✅ You're in!

### Step 4: Explore Features (90 seconds)
- 📊 **Dashboard**: See overview and statistics
- 📦 **Items**: View 20 pre-loaded products
- 👥 **Agents**: Browse 15 suppliers
- 📝 **Orders**: Create a new order with multiple items
- 📈 **Reports**: View best sellers and analytics
- 🖨️ **Print**: Click print icon on any order

---

## 🎯 Quick Feature Tour

### Create Your First Order
1. Click **Orders** → **Create New Order**
2. Select an agent from dropdown
3. Click **Add Item** button
4. Choose an item (prices auto-fill)
5. Set quantity
6. Click **Save Order**
7. 🎉 Done! View your order invoice

### View Reports
1. Click **Reports** in navigation
2. See:
   - 🏆 Best selling items (ranked)
   - 🛒 Customer purchases by agent
   - 📊 Detailed analytics

---

## 🔑 Login Credentials

| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Admin |
| john_doe | user123 | User |
| jane_smith | user123 | User |

---

## 🌐 URLs

- **Home**: https://localhost:5001
- **Login**: https://localhost:5001/Auth/Login
- **Dashboard**: https://localhost:5001/Dashboard/Index
- **Items**: https://localhost:5001/Items/Index
- **Agents**: https://localhost:5001/Agents/Index
- **Orders**: https://localhost:5001/Orders/Index
- **Reports**: https://localhost:5001/Reports/Index

---

## 🛠️ Troubleshooting

### Issue: Connection error
**Solution**: Update connection string in `appsettings.json` to match your SQL Server instance.

### Issue: Database not found
**Solution**: Run the `CreateDatabase.sql` script in SSMS.

### Issue: Port already in use
**Solution**: Stop other applications using ports 5000/5001 or change ports in `launchSettings.json`.

---

## 📱 Screenshots Location

All UI screenshots should be captured and placed in a `/Screenshots` folder for your report.

### Recommended Screenshots:
1. Login Page
2. Dashboard
3. Items List
4. Create New Item Form
5. Agents List
6. Create New Agent Form
7. Orders List
8. Create Order Form (with multiple items)
9. Order Invoice/Print View
10. Reports Page (all three reports)

---

## 📋 Features Checklist

Use this for your demonstration:

- [ ] Login with admin credentials
- [ ] View dashboard statistics
- [ ] Browse items list
- [ ] Create a new item
- [ ] Browse agents list
- [ ] Create a new agent
- [ ] View orders list
- [ ] Create a new order with 3+ items
- [ ] Print an order invoice
- [ ] View best selling items report
- [ ] View customer purchases report
- [ ] View detailed purchase analytics
- [ ] Logout

---

## 💡 Demo Tips

### For Presentation:
1. **Start with Login**: Show authentication works
2. **Dashboard First**: Give overview of system
3. **Show CRUD**: Create item, agent, then order
4. **Highlight Order Creation**: Show dynamic multi-item addition
5. **Print Invoice**: Demonstrate professional output
6. **End with Reports**: Show all analytics

### Talking Points:
- ✅ Database First approach with EF Core
- ✅ Modern, responsive UI with Bootstrap 5
- ✅ Session-based authentication
- ✅ Dynamic order creation (one-to-many)
- ✅ Real-time calculations
- ✅ Professional print layouts
- ✅ Comprehensive reporting

---

## 🎓 Assignment Requirements Met

✅ **Requirement 1**: Login Form to Main Form → `/Auth/Login` to `/Dashboard/Index`  
✅ **Requirement 2**: Forms for adding products, agents, orders → All CRUD pages created  
✅ **Requirement 3**: Order form with print/report button → Print button on orders  
✅ **Requirement 4**: Filter reports → 3 comprehensive reports created  
✅ **Extra**: Modern UI, session management, validation, etc.  

---

## 📊 Sample Data Summary

The database includes:
- **3 Users** (different roles)
- **20 Items** (electronics & gadgets)
- **15 Agents** (various suppliers)
- **25 Orders** (different statuses)
- **35 Order Details** (order line items)

**Total: 98 records** - Exceeds 15-30 rows requirement! ✅

---

## 🎨 UI Highlights

- Gradient purple-blue theme
- Animated card hover effects
- Color-coded status badges
- Font Awesome icons throughout
- Responsive design (mobile-friendly)
- Print-optimized invoice layout

---

## ⚡ Quick Commands

```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run

# Run on specific ports
dotnet run --urls "http://localhost:5000;https://localhost:5001"

# Scaffold database (if needed to regenerate models)
dotnet ef dbcontext scaffold "Server=DESKTOP-295DC70\SQLEXPRESS;Database=OrderManagementDB;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context-dir Data --context OrderManagementDbContext --force
```

---

## 📞 Need Help?

**Email**: tg_phamthaikytrung@tdtu.edu.vn  
**Subject**: SE Lab Assignment 2 - Exercise 3  

---

## ✨ You're Ready!

Your Order Management System is fully functional and ready for demonstration. Good luck with your presentation! 🎉

---

**Last Updated**: December 8, 2025  
**Version**: 1.0  
**Status**: Production Ready ✅

