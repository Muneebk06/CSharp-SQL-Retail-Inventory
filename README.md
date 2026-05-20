# CSharp-SQL-Retail-Inventory
A complete C# WinForms Inventory Management System featuring an Advanced SQL Server backend with automated triggers, stored procedures, and dynamic reporting.
# 📦 Retail Inventory Management System

A robust, enterprise-grade Inventory Management System built with **C# (.NET WinForms)** and backed by an advanced **Microsoft SQL Server** database. 

This system was designed to handle real-world retail workflows, ensuring data integrity through relational database design, automated triggers, and secure transaction processing.

## 🚀 Key Features

* **Secure CRUD Operations:** Manage product catalogs and supplier master data securely using parameterized Stored Procedures to prevent SQL injection.
* **Automated Stock Tracking:** Dynamic inventory deduction and addition handled entirely via backend SQL logic.
* **Financial Reporting Engine:** Real-time generation of Sales Orders and Purchase Orders using dynamic `INNER JOIN` operations without duplicating data.
* **Proactive Alert System:** An autonomous `AFTER UPDATE` SQL Trigger that monitors inventory levels and logs a "Danger Zone" alert whenever product stock drops below a defined threshold.

## 💻 Tech Stack
* **Frontend:** C#, Windows Forms (WinForms), ADO.NET
* **Backend:** Microsoft SQL Server (T-SQL)
* **Database Concepts Utilized:** Stored Procedures, Triggers, Views, Scalar Functions, Primary/Foreign Key Constraints, Relational Joins.

## 📸 Interface Previews
![Dashboard Preview](link_to_dashboard_image)<img width="2453" height="1354" alt="image" src="https://github.com/user-attachments/assets/70d51af4-61d8-4fab-b993-fbea10f6cbb5" />

![Order Management](link_to_order_image)<img width="2402" height="1214" alt="image" src="https://github.com/user-attachments/assets/a746f8fa-ec43-4d50-8e72-10a5366c4839" />


## 🛠️ How to Run Locally

### 1. Database Setup
1. Clone this repository to your local machine.
2. Open **SQL Server Management Studio (SSMS)**.
3. Locate the `Database_Scripts` folder in this repository.
4. Execute `1_Create_Tables_And_Triggers.sql` to build the schema.
5. (Optional) Execute `2_Insert_Mock_Data.sql` to populate the system with realistic retail data.

### 2. Application Setup
1. Open the `.sln` file in **Visual Studio**.
2. Open the `DbConnection.cs` file.
3. Update the `connectionString` to point to your local SQL Server instance:
   `Data Source=YOUR_SERVER_NAME;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True;`
4. Build and Run (`F5`).

## 👨‍💻 Author
**Muneeb Ur Rehman**
