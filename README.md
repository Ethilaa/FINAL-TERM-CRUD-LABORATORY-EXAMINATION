# 📦 Smart Inventory Management System (OOP2, Auth & SQL Server CRUD)

**Student:** Torsa Tabassum Ethila (`22-48324-3`) | **Section:** P | **Course:** CSC 2210 – Object-Oriented Programming 2 (C#)

A desktop **Inventory Management System** built with **C# Windows Forms (.NET 8.0)** and **Microsoft SQL Server (ADO.NET)**. It demonstrates Object-Oriented Programming (abstraction, encapsulation, inheritance, polymorphism), **Sign-Up & Sign-In authentication with salted SHA-256 password hashing**, parameterized SQL queries, and full CRUD operations bound to a `DataGridView`.

---

## 🔐 Authentication & Default Credentials

- **Database:** `InventoryOOP2_AssignmentDB` (separate from the original `InventoryDB` so existing data is untouched).
- **Password Hashing:** 16-byte cryptographic random salt (`RandomNumberGenerator`) + `SHA256`, stored as `Base64(salt):Base64(hash)` and verified in constant time (`CryptographicOperations.FixedTimeEquals`).
- New accounts can be registered via **Create Account** on the Sign-In form.

---

## 📸 Application Screenshots

### 1. Sign-In Screen
![Sign-In Screen](screenshots/01_signin_screen.png)

### 2. Sign-Up Screen (Create Account)
![Sign-Up Screen](screenshots/02_signup_screen.png)

### 3. Main Dashboard & DataGridView (Read)
![Main Dashboard](screenshots/03_main_dashboard.png)

### 4. Row Selection & Update View (`P03` Selected, Primary Key Locked)
![Row Selection & Update](screenshots/04_row_selection_update.png)

### 5. Create New Product (`P05` with Stock Status)
![Create Product](screenshots/05_create_product.png)

### 6. Real-Time Live Search Filter (LINQ)
![Live Search Filter](screenshots/06_live_search_filter.png)

### 7. Delete Confirmation Dialog
![Delete Confirmation](screenshots/07_delete_confirmation.png)

---

## 🗄️ Database Schema (`InventoryOOP2_AssignmentDB`)

Defined in [`schema.sql`](schema.sql) and [`database.sql`](database.sql):
- **`Products`:** `Id` (PK), `Name`, `Price` (`CHECK > 0`), `Quantity` (`CHECK >= 0`), `Type`, `ExpiryDate`, `StockStatus`
- **`Users`:** `Id` (`IDENTITY` PK), `Username` (`UNIQUE`), `FullName`, `PasswordHash` (`NVARCHAR(256)`), `Role`, `CreatedAt`

---

## 📂 Project Structure

```
InventoryOOP2 Assignment/
├── Program.cs                              # Entry point (Sign-In -> InventoryForm -> Logout loop)
├── schema.sql                              # MSSQL schema & initial seed script
├── App.config                              # SQL Server connection string (InventoryOOP2_AssignmentDB)
├── InventoryOOP2.csproj / .sln              # .NET 8.0 WinForms project files
├── README.md                               # Project documentation
├── InventoryOOP2 Report.pdf                 # Completed AIUB CO3 Report (HD PDF)
├── Forms/
│   ├── InventoryForm.cs                    # Main CRUD & DataGridView form + Logout button
│   ├── InventoryForm.Designer.cs
│   ├── InventoryForm.resx
│   ├── SignInForm.cs                       # Sign-In UI logic
│   ├── SignInForm.Designer.cs              # Sign-In Designer layout
│   ├── SignUpForm.cs                       # Sign-Up UI logic
│   └── SignUpForm.Designer.cs              # Sign-Up Designer layout
├── Models/
│   ├── Product.cs, GeneralProduct.cs, PerishableProduct.cs
│   ├── Inventory.cs                        # BindingList<Product> collection
│   └── User.cs                             # Authenticated user model
├── Data/
│   ├── DbConfig.cs, InventoryDb.cs         # Parameterized ADO.NET data access layer
│   └── database.sql                        # Full database script
├── Security/
│   └── PasswordHasher.cs                   # Salted SHA-256 hashing & verification
└── screenshots/                            # 7 HD application screenshots
```
