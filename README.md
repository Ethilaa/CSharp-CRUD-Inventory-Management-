# 📦 Smart Inventory Management System (OOP & SQL Server CRUD)

[![C#](https://img.shields.io/badge/Language-C%23-blue.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Framework](https://img.shields.io/badge/Framework-.NET%208.0%20WinForms-purple.svg)](https://dotnet.microsoft.com/)
[![Database](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server-red.svg)](https://www.microsoft.com/en-us/sql-server)
[![Architecture](https://img.shields.io/badge/Design-OOP%20Polymorphism%20%26%20Encapsulation-green.svg)]()
[![CRUD](https://img.shields.io/badge/Features-Complete%20CRUD%20Operations-orange.svg)]()

> **Course:** CSC 2210 - Object Oriented Programming 2  
> **Topic:** Lab 06 & Lab 10: OOP Behind GUI, Inheritance, DataGridView & SQL Server Integration

A robust, enterprise-grade desktop **Inventory Management System** built with **C# Windows Forms** and **Microsoft SQL Server (ADO.NET)**. Designed strictly following Object-Oriented Programming (OOP) design patterns, this application demonstrates separation of business logic from GUI, runtime polymorphism, encapsulation with validation, generic data binding, and persistent relational database storage with full CRUD capabilities.

---

## 📸 Application Screenshots

### 1. Main Dashboard & Inventory Table
Displays active products in a formatted `DataGridView` (`N2` currency formatting, styled headers, and stock status indicators). Notice that only the relevant unit `Price (Tk)` is displayed and the status strip has been replaced with a clean, streamlined window layout:
![Main Dashboard](screenshots/01_main_dashboard.png)

---

### 2. Row Selection & Detail Inspection (Read / Update)
Clicking any row in the `DataGridView` loads the product into the input form. The **Product ID** is locked (`ReadOnly = true`) to preserve database primary key integrity, and perishable properties (such as Expiry Date) are toggled dynamically:
![Row Selection](screenshots/02_row_selection_crud.png)

---

### 3. Adding New Products with Custom Stock Status Dropdown
Input fields allow rapid entry of General or Perishable goods. Users can either let the system calculate stock status from quantity or manually select a custom status (`In Stock`, `Low Stock`, `Out of Stock`, `Expired`) from the dropdown:
![Add Product](screenshots/03_add_product_and_stock_status.png)

---

### 4. Real-time Live Search Filter (LINQ)
As the user types into the Search box, products matching the ID or Name are instantly filtered using LINQ queries without mutating the underlying database or inventory collection:
![Live Search Filter](screenshots/04_live_search_filter.png)

---

## 🌟 Key Features & Functionalities

| Feature | Description |
| :--- | :--- |
| **Complete CRUD Operations** | Full **Create**, **Read**, **Update**, and **Delete** capabilities directly synchronized between the UI, in-memory collection, and Microsoft SQL Server. |
| **Standardized Product IDs** | Automated ID normalization (`P01`, `P02`, `P03`, `P04`...) with auto-sequencing when adding new products. |
| **Interactive Stock Status Dropdown** | Choose or update stock status directly from the left control panel (`In Stock`, `Low Stock`, `Out of Stock`, `Expired`). |
| **Color-Coded Status Grid** | Visual feedback inside the DataGridView (Green = In Stock, Orange = Low Stock, Red = Out of Stock/Expired). |
| **Polymorphic Calculations** | Perishable items automatically calculate remaining days (`DaysLeft`), discount rates, and expiry notes. |
| **Instant LINQ Search** | Non-destructive real-time search across Product ID and Product Name. |
| **Resilient Database Fallback** | Auto-probes local SQL instances (`(localdb)\MSSQLLocalDB`, `localhost`, `.\SQLEXPRESS`). If SQL Server is temporarily offline, seamlessly runs in in-memory mode without crashing. |

---

## 🧬 Object-Oriented Programming (OOP) Architecture

This project strictly follows the required academic and professional design principles:

```
                  +-----------------------------------+
                  |        <<Abstract>> Product        |
                  +-----------------------------------+
                  | - id: string                      |
                  | - name: string                    |
                  | - price: decimal                  |
                  | - quantity: int                   |
                  | # statusOverride: string          |
                  +-----------------------------------+
                  | + abstract Type: string           |
                  | + virtual FinalPrice: decimal     |
                  | + virtual Note: string            |
                  | + virtual StockStatus: string     |
                  | + StockValue: decimal             |
                  +-----------------------------------+
                                    ^
                                    |
          +-------------------------+-------------------------+
          |                                                   |
+---------------------+                             +-----------------------+
|   GeneralProduct    |                             |   PerishableProduct   |
+---------------------+                             +-----------------------+
| + Type: "General"   |                             | + ExpiryDate: DateTime|
+---------------------+                             +-----------------------+
                                                    | + Type: "Perishable"  |
                                                    | + FinalPrice (20% off)|
                                                    | + Note (Days Left)    |
                                                    | + StockStatus         |
                                                    +-----------------------+
```

1. **Encapsulation**:
   - `name`, `price`, and `quantity` have private backing fields.
   - Property setters enforce domain validation and throw `ArgumentException` for invalid values (e.g., empty name, zero/negative price, negative quantity).
2. **Abstraction**:
   - `Product` is an `abstract` base class preventing direct instantiation.
   - Requires concrete classes to implement `public abstract string Type { get; }`.
3. **Inheritance**:
   - `GeneralProduct` and `PerishableProduct` inherit from `Product` and invoke `base(id, name, price, quantity)`.
   - `PerishableProduct` introduces domain-specific fields like `ExpiryDate`.
4. **Polymorphism**:
   - `FinalPrice`, `Note`, and `StockStatus` are `virtual` members in `Product` and overridden in `PerishableProduct`.
   - The UI and collections interact with base references (`Product`), executing the derived behavior at runtime without knowing the exact concrete type.
5. **Generic Collections**:
   - Uses `BindingList<Product>` connected to a `BindingSource` to notify `DataGridView` of real-time additions and removals.

---

## 🗄️ Database Schema & Relational Design

The relational database architecture is defined in **[`schema.sql`](schema.sql)** (and **[`database.sql`](database.sql)**):

### Table: `Products`
| Column Name | Data Type | Nullable | Description | Constraints |
| :--- | :--- | :--- | :--- | :--- |
| `Id` | `NVARCHAR(50)` | No | Primary identifier (e.g., `P01`, `P02`) | **PRIMARY KEY** |
| `Name` | `NVARCHAR(100)` | No | Name / Description of the product | NOT NULL |
| `Price` | `DECIMAL(18, 2)` | No | Regular unit price in BDT (Tk) | CHECK (`Price > 0`) |
| `Quantity` | `INT` | No | Available units in inventory | CHECK (`Quantity >= 0`) |
| `Type` | `NVARCHAR(50)` | No | Category (`General` or `Perishable`) | NOT NULL |
| `ExpiryDate` | `DATETIME` | Yes | Expiry timestamp for perishable goods | NULL for General |
| `StockStatus` | `NVARCHAR(50)` | Yes | Status (`In Stock`, `Low Stock`, etc.) | NULL permitted |

### Schema Script Execution
To execute or verify the schema, run the script in **SSMS** or Visual Studio **SQL Server Object Explorer**:
```sql
-- See schema.sql for full script
CREATE DATABASE InventoryDB;
GO
USE InventoryDB;
GO

CREATE TABLE Products (
    Id          NVARCHAR(50)    NOT NULL PRIMARY KEY,
    Name        NVARCHAR(100)   NOT NULL,
    Price       DECIMAL(18, 2)  NOT NULL CHECK (Price > 0),
    Quantity    INT             NOT NULL CHECK (Quantity >= 0),
    Type        NVARCHAR(50)    NOT NULL,
    ExpiryDate  DATETIME        NULL,
    StockStatus NVARCHAR(50)    NULL
);
```

---

## 📂 Project Directory Structure

```
InventoryOOP/
│── .gitignore                   # Excludes build output (bin, obj, .vs)
│── InventoryOOP.sln             # Visual Studio Solution File
│── InventoryOOP.csproj          # Project configuration (.NET 8.0 Windows Forms)
│── App.config                   # SQL Server Connection String Configuration
│── schema.sql                   # Official Database Schema & DDL Script
│── database.sql                 # SQL Server Database Script & Seed Data
│── Program.cs                   # Application Entry Point & Screenshot Mode
│── Product.cs                   # Abstract base class (Encapsulation, Validation, Abstraction)
│── GeneralProduct.cs            # Derived General Product
│── PerishableProduct.cs         # Derived Perishable Product (Expiry, Polymorphic Discounts)
│── Inventory.cs                 # In-Memory Generic Collection Manager (BindingList<Product>)
│── InventoryDb.cs               # ADO.NET Data Access Layer (SQL Server CRUD & Auto-Setup)
│── DbConfig.cs                  # Dynamic Connection String & Config Manager
│── InventoryForm.cs             # GUI Controller & Event Handlers
│── InventoryForm.Designer.cs    # Windows Forms Designer Code
│── screenshots/                 # Application Screenshots for GitHub
│   ├── 01_main_dashboard.png
│   ├── 02_row_selection_crud.png
│   ├── 03_add_product_and_stock_status.png
│   └── 04_live_search_filter.png
└── README.md                    # Project Documentation
```

---

## 🚀 How to Open and Run in Visual Studio

### Prerequisites
- [Visual Studio 2022 / 2026](https://visualstudio.microsoft.com/) with **.NET Desktop Development** workload installed.
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- **Microsoft SQL Server** (LocalDB, SQL Express, or Default MSSQL instance).

### Execution Steps
1. **Clone or Download Repository**:
   ```bash
   git clone <your-repository-url>
   ```
2. **Open Solution**:
   - Double-click `InventoryOOP.sln` to open it directly in Visual Studio.
3. **Database Connection Setup**:
   - If using Visual Studio's default LocalDB, the application automatically connects to `(localdb)\MSSQLLocalDB` and creates the `Products` table on launch!
   - If using SQL Server Express or Localhost, verify the connection string in [`App.config`](App.config):
     ```xml
     <connectionStrings>
       <add name="InventoryDbConn" 
            connectionString="Server=localhost;Database=InventoryDB;Integrated Security=True;TrustServerCertificate=True;" 
            providerName="System.Data.SqlClient" />
     </connectionStrings>
     ```
4. **Run**:
   - Press **`F5`** or click the **Start** button in Visual Studio.

---

## 📝 Viva Questions & Answers (Lab Rubric Defense)

1. **Why is `Product` declared abstract? What error occurs if you write `new Product(...)`?**
   - **Answer:** `Product` represents an abstract concept; in our inventory domain, every physical item must be either a `GeneralProduct` or a `PerishableProduct`. Instantiating `new Product(...)` results in compilation error **CS0144**: *"Cannot create an instance of the abstract type or interface 'Product'"*.
2. **What is the difference between `virtual` and `abstract` members?**
   - **Answer:** An `abstract` member provides only a signature and **must** be implemented by derived non-abstract classes. A `virtual` member provides a default base implementation that derived classes **may** optionally override.
3. **What does `DataBoundItem` return when clicking a DataGridView row?**
   - **Answer:** It returns a reference to the actual underlying business object bound to that row (in this case, casting to `(Product)dgvProducts.Rows[e.RowIndex].DataBoundItem`).
4. **Why use `BindingList<T>` instead of `List<T>` for the DataGridView?**
   - **Answer:** `BindingList<T>` implements the `IBindingList` interface, which fires `ListChanged` events when objects are added, modified, or deleted, automatically synchronizing the GUI grid without requiring manual rebinding.

---

## 📄 License & Attribution
Developed for academic coursework in **CSC 2210: Object Oriented Programming 2**. Open for educational and reference purposes.
