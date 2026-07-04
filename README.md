<div align="center">

# 💊 Pharmacy Management System

### Modern Pharmacy Management System built with ASP.NET Core MVC

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=.net)
![C#](https://img.shields.io/badge/C%23-Programming-239120?style=for-the-badge&logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-red?style=for-the-badge&logo=microsoftsqlserver)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-68217A?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap)

A complete Pharmacy Management System developed using **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**, following Clean Architecture principles with **Repository Pattern**, **Service Layer**, and **Dependency Injection**.

</div>

---

# 📖 About

This project is designed to simplify pharmacy management by providing an integrated system for managing medicines, suppliers, customers, purchases, sales, inventory, reports, and employees.

The application follows modern software engineering practices to ensure maintainability, scalability, and clean code organization.

---

# ✨ Features

## 💊 Medicine Management

- Add Medicine
- Update Medicine
- Delete Medicine
- Search Medicines
- Medicine Details
- Expiration Date Tracking
- Stock Quantity Management
- Low Stock Detection

---

## 📂 Categories

- Add Category
- Edit Category
- Delete Category

---

## 🏭 Manufacturers

- Manage Manufacturers
- Link Medicines to Manufacturers

---

## 🚚 Suppliers

- Supplier Management
- Purchase History

---

## 👥 Customers

- Customer Management
- Purchase History

---

## 🧾 Sales

- Create Invoice
- Multiple Medicines per Invoice
- Automatic Total Calculation
- Discount Support
- Stock Update
- Invoice Management

---

## 📦 Purchases

- Purchase Invoices
- Supplier Integration
- Automatic Stock Increase

---

## 📊 Inventory

- Current Stock
- Low Stock Medicines
- Expired Medicines
- Inventory Monitoring

---

## 📈 Reports

- Sales Reports
- Purchase Reports
- Inventory Reports
- Expired Medicines Report
- Low Stock Report

---

## 👨‍💼 Employees

- Employee Management

---

## 🔐 Authentication

- Login System
- Role-based Authorization
- Admin
- Pharmacist
- Cashier

---

# 🛠 Technologies

| Technology | Description |
|------------|-------------|
| ASP.NET Core MVC | Web Framework |
| C# | Programming Language |
| Entity Framework Core | ORM |
| SQL Server | Database |
| LINQ | Data Query |
| Bootstrap 5 | UI Framework |
| HTML5 | Markup |
| CSS3 | Styling |
| JavaScript | Client-side Logic |

---

# 🏗 Project Structure

```
Pharmacy
│
├── Controllers
├── Models
├── Views
├── Data
├── Repository
│   ├── Interfaces
│   └── Implementations
├── Services
├── wwwroot
│   ├── css
│   ├── js
│   ├── images
│   └── uploads
├── Program.cs
├── appsettings.json
└── README.md
```

---

# 📂 Folder Description

| Folder | Description |
|---------|-------------|
| Controllers | Handle user requests |
| Models | Application Models |
| Views | Razor Pages |
| Data | DbContext & Database Configuration |
| Repository | Database Access Layer |
| Services | Business Logic |
| wwwroot | Static Files |

---

# 🗄 Database

The project uses:

- SQL Server
- Entity Framework Core
- Code First Approach
- Migrations
- SQL Relationships
- Navigation Properties

---

# 🏛 Design Patterns

## Repository Pattern

Separates database access from business logic.

---

## Generic Repository

Reusable CRUD operations for all entities.

---

## Service Layer

Contains business logic such as:

- Processing Sales
- Processing Purchases
- Stock Validation
- Price Calculation
- Inventory Updates

---

## Dependency Injection

Repositories and Services are injected using ASP.NET Core DI.

---

## MVC Pattern

- Model
- View
- Controller

---

# 🚀 Installation

## Clone Repository

```bash
git clone https://github.com/ziadfayad871/Pharmacy.git
```

---

## Open Solution

Open the solution in **Visual Studio 2022**.

---

## Configure Database

Edit:

```
appsettings.json
```

Update the SQL Server Connection String.

---

## Apply Migrations

```powershell
Update-Database
```

or

```powershell
dotnet ef database update
```

---

## Run Project

Press

```
F5
```

or

```bash
dotnet run
```

---

# 📸 Screenshots

## Dashboard

> *(Add screenshot here)*

---

## Medicines

> *(Add screenshot here)*

---

## Sales

> *(Add screenshot here)*

---

## Purchases

> *(Add screenshot here)*

---

## Reports

> *(Add screenshot here)*

---

## Inventory

> *(Add screenshot here)*

---

# 📌 Future Improvements

- 📷 Barcode Scanner
- 🖼 Medicine Image Upload
- 📧 Email Notifications
- 📱 SMS Notifications
- 💊 Prescription Management
- ⏰ Expiration Alerts
- 📊 Advanced Dashboard Analytics
- 🤖 AI Medicine Recommendation
- 🌐 Supplier Portal
- 🎁 Customer Loyalty Program
- ☁ Cloud Deployment
- 📱 Mobile Application

---

# 🤝 Contributing

Contributions are welcome.

1. Fork the repository.
2. Create a new branch.
3. Commit your changes.
4. Push your branch.
5. Open a Pull Request.

---

# 📄 License

This project is licensed under the **MIT License**.

---

# 👨‍💻 Author

**Ziad Fayad**

- GitHub: https://github.com/ziadfayad871
- LinkedIn: *https://www.linkedin.com/in/zeyad-youssef-62ba95354?utm_source=share_via&utm_content=profile&utm_medium=member_android*
- Email: *zyadfyad56@gmail.com*

---

<div align="center">

### ⭐ If you like this project, don't forget to give it a Star!

Made with ❤️ using ASP.NET Core MVC

</div>
