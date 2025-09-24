# 🏥 Core Practice Migration Tool

A desktop tool for migrating patient and treatment data from CSV files into a SQL Server database. Automatically generates invoices and invoice line items based on imported data.

---

## 🚀 How to Use

### 1️⃣ Run SQL Script
You can run the provided SQL file DB and Table Creation Query.sql to create the database and tables:

- `tblPatient`
- `tblTreatment`
- `tblInvoice`
- `tblInvoiceLineItem`

---

### 2️⃣ Configure Database Connection
Check your `appsettings.json` (or configuration file) and set your proper database connection string:

```json
"ConnectionStrings": {
    "CorePracticeDb": "Server=YOUR_SERVER;Database=CorePracticeMigrationDB;Trusted_Connection=True;"
}
```

### 3️⃣ Load CSV Files

- Click **Load Patients** to select your patient CSV file.
- Click **Load Treatments** to select your treatment CSV file.
  
⚠️ Make sure CSV columns match expected mappings or update the CSV loader logic.

### 4️⃣ Verify Data

- Loaded rows are displayed in the application grid.
- Review the data for accuracy before ingesting.

### 5️⃣ Ingest Data

- Click **Ingest** to start the migration.
- The application will:
  - Validate data
  - Insert patients and treatments
  - Generate invoices and invoice line items
- If validation issues are found, you can choose to **continue** or **cancel**.

### 6️⃣ View Logs

- Logs and summary results are displayed in the app:

```text
Patients Inserted: X
Treatments Inserted: X
Invoices Created: X
Invoice Lines Created: X
```

## 🛠 Technology Used

| Technology | Purpose |
|-----------|--------|
| .NET 8 | Application runtime |
| Dapper | Lightweight ORM for database operations |
| CsvHelper | CSV parsing |
| Microsoft.Data.SqlClient | SQL Server connectivity |

---

## ⚠️ Notes

- Ensure the `Patient` model includes all database fields, including:
  - `Middlename`
  - `PreferredName`
  - `Title`
  - `Occupation`
  - `CompanyName`
- Invoice numbers can be generated via a SQL sequence or in C#.
- CSV columns should match expected mappings; otherwise, update the loader logic.

## 👤 Author

Sherwin Ronquillo
