# 🎙️ Video Demonstration Speech Script
### Project: Smart Inventory Management System
**Course:** CSC 2210 - Object Oriented Programming 2  
**Target Duration:** 3 - 4 Minutes  
**PDF Version:** [Presentation_Speech.pdf](Presentation_Speech.pdf)

---

## ⏱️ Part 1: Introduction & Project Overview (0:00 - 0:30)
> **🎬 Screen Action:** Visual Studio ওপেন রাখুন এবং Solution Explorer প্রদর্শন করুন।

**Spoken Speech:**  
"Hello Sir, Welcome to the project demonstration of our **Smart Inventory Management System**. This project is developed using **C# Windows Forms (.NET 8)** with **Microsoft SQL Server** as the relational database backend.

The main objective of this project is to implement a robust, layered architecture where business rules and data models are strictly separated from the GUI, strictly following core **Object-Oriented Programming (OOP)** principles and complete **CRUD** functionality."

---

## ⏱️ Part 2: Visual Studio Architecture & Classes (0:30 - 1:30)
> **🎬 Screen Action:** Solution Explorer-এ এক এক করে ক্লাসগুলো সিলেক্ট করে দেখান।

**Spoken Speech:**  
"Let's examine the class structure in Visual Studio. We have organized the project into modular classes:

1. **`Product.cs` (Abstract Base Class):**  
   Represents the base product model. It achieves **Encapsulation** through private fields (`name`, `price`, `quantity`) with validated property setters that reject negative or zero values. It enforces **Abstraction** through `public abstract string Type { get; }`.
2. **`GeneralProduct.cs` & `PerishableProduct.cs` (Inheritance & Polymorphism):**  
   Both inherit from `Product`. `PerishableProduct` adds `ExpiryDate` and demonstrates **Polymorphism** by overriding `FinalPrice` (giving 20% discount if 3 days or less remain before expiry) and overriding `StockStatus` to dynamically flag 'Expired'.
3. **`Inventory.cs` (In-Memory Collection):**  
   Manages an internal `BindingList<Product>` that automatically synchronizes with the GUI DataGridView.
4. **`InventoryDb.cs` (Data Access Layer):**  
   Implements the complete ADO.NET CRUD operations communicating with SQL Server.
5. **`InventoryForm.cs`:**  
   The Presentation Layer providing an interactive user interface with full CRUD controls, LINQ search, and custom stock status management."

---

## ⏱️ Part 3: SQL Server Database, Table & Constraints (1:30 - 2:15)
> **🎬 Screen Action:** SQL Server Management Studio (SSMS) অথবা `schema.sql` ফাইলটি ওপেন করে টেবিল স্ট্রাকচার দেখান।

**Spoken Speech:**  
"Now, moving to the database side: our relational database is named **InventoryDB**. It contains the core table named **Products** defined in `schema.sql`:

- **`Id`** (`NVARCHAR(50)`): Primary Key, normalized as P01, P02, P03...
- **`Name`** (`NVARCHAR(100)`): Product name / description, NOT NULL.
- **`Price`** (`DECIMAL(18,2)`): Unit price with Check Constraint `Price > 0`.
- **`Quantity`** (`INT`): Stock quantity with Check Constraint `Quantity >= 0`.
- **`Type`** (`NVARCHAR(50)`): Product category (`General` or `Perishable`).
- **`ExpiryDate`** (`DATETIME NULL`): Tracks perishable expiry date.
- **`StockStatus`** (`NVARCHAR(50) NULL`): Stores status like `In Stock`, `Low Stock`, `Out of Stock`, `Expired`.

The database enforces data integrity using strict Primary Keys and Check constraints."

---

## ⏱️ Part 4: Database Connection Architecture (2:15 - 2:45)
> **🎬 Screen Action:** `App.config` ফাইল এবং `InventoryDb.cs`-এর কানেকশন মেথড দেখান।

**Spoken Speech:**  
"To establish communication between C# and SQL Server, we used standard **ADO.NET**:

1. **Connection String Configuration:**  
   Centralized in `App.config` under `<connectionStrings>`, allowing seamless connection to LocalDB, localhost, or SQLEXPRESS.
2. **Smart Probing & Auto-Setup:**  
   `InventoryDb.cs` automatically tests local SQL servers on startup, creates the `Products` table if not present, and seeds initial data.
3. **Security with Parameterized Queries:**  
   All SQL statements (`INSERT`, `UPDATE`, `DELETE`, `SELECT`) use `SqlCommand.Parameters.AddWithValue()`, preventing any possibility of **SQL Injection** attacks.
4. **Resilient Fallback:**  
   If SQL Server is offline, the app alerts the user and smoothly runs in in-memory mode without crashing."

---

## ⏱️ Part 5: Live UI Demonstration (CRUD in Action) (2:45 - 3:45)
> **🎬 Screen Action:** Visual Studio-তে **F5** চেপে অ্যাপটি চালু করুন এবং লাইভ অপারেশনগুলো করে দেখান।

**Spoken Speech:**  
"Now let's run the application live (Press F5):

1. **Connected State & Read:**  
   Look at the title bar: it shows `[SQL Connected: ServerName -> InventoryDB]`. The DataGridView loads products (P01, P02, P03, P04) with unit prices formatted as `N2` and color-coded stock statuses (Green for In Stock).
2. **Create (Add):**  
   Notice the ID box automatically suggests the next available ID: **P05**. Let's add a perishable product: 'Farm Fresh Eggs', Price: 150, Qty: 8, Type: Perishable, Expiry Date. We can select **'Low Stock'** from the Stock Status dropdown and click **Add**. It immediately saves to SQL Server and updates the grid.
3. **Update:**  
   Click any row—for example P03. Notice the Product ID is locked (`ReadOnly = true`) to protect the primary key. We can change the price or choose a different Stock Status from the dropdown and click **Update**.
4. **Live Search:**  
   Type 'milk' in the search box—LINQ instantly filters matching rows without querying or altering database state.
5. **Delete:**  
   Select a row, click **Delete**. A confirmation dialog appears. Clicking 'Yes' removes it from both SQL Server and the DataGridView.
6. **Persistence Verification:**  
   If we close the app and restart it, all our changes persist permanently in SQL Server."

---

## ⏱️ Part 6: Conclusion (3:45 - 4:00)
**Spoken Speech:**  
"In summary, this project cleanly satisfies all requirements of Lab 06 and Lab 10: pure OOP architecture with Encapsulation, Abstraction, Inheritance, and Polymorphism, combined with a production-ready SQL Server database and full CRUD operations. 

Thank you, Sir!"
