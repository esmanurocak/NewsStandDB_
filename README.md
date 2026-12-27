# NewsStandDB

A simple and structured database management application for tracking newspaper and magazine newsstand subscriptions. Built with **Microsoft SQL Server (T-SQL)** and **C# (.NET Windows Forms)**, the project covers subscription management, payment tracking, and reporting through relational database design, triggers, and stored procedures.

## Features

- **Subscription Management:** Record, update, and monitor customer subscriptions for newspapers and magazines.
- **Payment Tracking:** Manage subscription payments and keep payment records synchronized with automated database logic.
- **Reporting:** View and summarize subscription and payment data through structured SQL queries and reports.
- **Database Automation:** Uses T-SQL **triggers** and **stored procedures** to enforce data consistency and simplify repetitive operations.
- **Desktop Interface:** Clean Windows Forms interface built for easy interaction and demonstration.

## Modules

- **Subscriptions:** Customer and publication subscription records.
- **Payments:** Payment entries, status tracking, and trigger-backed updates.
- **Reports:** Summary views and report generation for subscription activity.

## Tech Stack

- **Database:** Microsoft SQL Server (T-SQL — tables, triggers, stored procedures)
- **Backend / UI:** C# (.NET Windows Forms)
- **Tools:** Visual Studio, SQL Server Management Studio (SSMS)

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/esmanurocak/NewsStandDB_.git](https://github.com/esmanurocak/NewsStandDB_.git)
   ```
2. **Set up the database:**
   - Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance.
   - Run the SQL scripts in the repository to create the `NewsStandDB` database, tables, triggers, and stored procedures.
3. **Configure the application:**
   - Open the solution file in **Visual Studio**.
   - Update the SQL Server connection string in the project configuration to match your local SQL Server instance name.
4. **Run the project:**
   - Build and start the Windows Forms application from Visual Studio.

## Project Context

Coursework project for the Department of Computer Engineering (English Program), **Düzce University**.

## Author

**Esmanur Ocak**
- GitHub: [esmanurocak](https://github.com/esmanurocak)
- LinkedIn: [esmanur-ocak-8433112b0](https://www.linkedin.com/in/esmanur-ocak-8433112b0)
