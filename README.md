# TourMaster: Tourist & Guide Management System

TourMaster is a professional Windows Forms application developed using **C#** and **ADO.NET**. The system manages the relationship between tourists, their booked spots, and guide assignments using a **Master-Detail** architecture.

## 🚀 Key Features

### 1. Master-Detail Management (Tourist & Spots)
- **Master Record:** Manage Tourist profiles (Name, Contact, etc.).
- **Detail Records:** A single tourist can book and visit multiple spots in a single entry. 
- Handles complex data relationships and ensures data integrity during CRUD operations.

### 2. Guide Management
- Separate CRUD module for managing professional guides.
- Track guide expertice and personal details.

### 3. Professional UI/UX
- Custom-styled **DataGridView** for seamless master-detail visualization.
- Interactive forms with validation for a "Smart & Standard" user experience.

## 🛠️ Tech Stack
- **Language:** C#
- **Framework:** .NET Framework 4.8 / Windows Forms
- **Data Access:** ADO.NET (Connected Architecture)
- **Database:** Microsoft SQL Server

## 📂 Database Scripts
The project includes two specialized SQL scripts located in the root folder:
1.  **`Database_Script.sql`**: Contains only the table schemas, constraints, and relationships. Use this for a clean setup.
2.  **`Database_with_Data.sql`**: Contains the full schema along with existing sample data for testing purposes.

## 📥 Installation & Setup

1.  **Clone the Repository:**
    ```bash
    git clone [https://github.com/your-username/TourMaster-WinForms-ADO.git](https://github.com/your-username/TourMaster-WinForms-ADO.git)
    ```
2.  **Database Configuration:**
    - Open **SQL Server Management Studio (SSMS)**.
    - Run either `Database_Script.sql` or `Database_with_Data.sql`.
    - Note your server name and database name.

3.  **Update Connection String:**
    - Open the project in **Visual Studio**.
    - Navigate to `App.config`.
    - Update the connection string with your local SQL Server credentials:
      ```xml
      <connectionStrings>
          <add name="TourDbConn" connectionString="Data Source=YOUR_SERVER;Initial Catalog=ProjectDb;Integrated Security=True;trustservercertificate=true;"  />
      </connectionStrings>
      ```

4.  **Build and Run:**
    - Press `F5` or click **Start** in Visual Studio.


---
**Developed by Sawon** *ASP.NET & Desktop Developer*
